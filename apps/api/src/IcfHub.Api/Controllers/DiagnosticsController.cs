using IcfHub.Application;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticsController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    [HttpGet("templates")]
    public async Task<ActionResult<IReadOnlyList<DiagnosticTemplateDto>>> Templates(Guid tenantId, CancellationToken cancellationToken)
    {
        var templates = await PublishedTemplates().OrderBy(item => item.Name).ThenByDescending(item => item.Version).ToListAsync(cancellationToken);
        var result = new List<DiagnosticTemplateDto>();
        foreach (var template in templates)
            result.Add(await TemplateDto(template, cancellationToken));
        return result;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiagnosticSummary>>> List(Guid tenantId, CancellationToken cancellationToken)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, cancellationToken);
        var global = IsGlobal(membership);
        var units = membership.UnitScopes.Select(item => item.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().Where(item => item.TenantId == tenantId &&
            (global || (item.UnitId.HasValue && units.Contains(item.UnitId.Value))))
            .OrderByDescending(item => item.CreatedAt).Take(50)
            .Select(item => new DiagnosticSummary(item.Id, item.DiagnosticTemplateId, item.UnitId, item.PeriodStart, item.PeriodEnd, item.Status))
            .ToListAsync(cancellationToken);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DiagnosticDetail>> Get(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var diagnostic = await Visible(tenantId, id, cancellationToken);
        return diagnostic is null ? NotFound() : await Detail(diagnostic, cancellationToken);
    }

    [HttpGet("{id:guid}/priority")]
    public async Task<ActionResult<DiagnosticPriority>> Priority(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var diagnostic = await Visible(tenantId, id, cancellationToken);
        if (diagnostic is null) return NotFound();
        var detail = await Detail(diagnostic, cancellationToken);
        var selected = (await PriorityHistory(tenantId, id, cancellationToken)).FirstOrDefault();
        if (selected is null) return DiagnosticPriorityRules.Evaluate(detail);
        var dimension = detail.Dimensions.Single(item => item.Id == selected.DimensionId);
        return new DiagnosticPriority("mvp-human-selection-v1", "selected", null, selected.Reason,
            id, diagnostic.UnitId, diagnostic.PeriodStart, diagnostic.PeriodEnd, detail.Template.Id, detail.Template.Version,
            dimension.Id, dimension.Name, null, selected.RunId, selected.Version, selected.ActorId, selected.CreatedAt);
    }

    private Task<List<DiagnosticPrioritySelection>> PriorityHistory(Guid tenantId, Guid id, CancellationToken ct) =>
        db.Database.SqlQuery<DiagnosticPrioritySelection>($"""
            SELECT run_id AS "RunId", dimension_id AS "DimensionId", version AS "Version",
              actor_id AS "ActorId", reason AS "Reason", created_at AS "CreatedAt"
            FROM hub_client.diagnostic_priorities WHERE tenant_id = {tenantId} AND diagnostic_id = {id}
            """).OrderByDescending(item => item.Version).ToListAsync(ct);

    [HttpPost("{id:guid}/priority")]
    public async Task<ActionResult<DiagnosticPriority>> SelectPriority(Guid tenantId, Guid id, SelectDiagnosticPriority request, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var diagnostic = await Visible(tenantId, id, ct);
        if (diagnostic is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length > 2000 || request.ExpectedVersion < 0)
            return ValidationProblem("Informe uma justificativa de até 2.000 caracteres.");
        if (diagnostic.Status != "completed" || !await db.Set<DiagnosticRun>().AnyAsync(run =>
            run.TenantId == tenantId && run.DiagnosticId == id && run.Id == request.RunId &&
            run.Status == "completed" && run.IdempotencyKey == ProvisionalDiagnosticRules.Version &&
            db.Set<DimensionScore>().Any(score => score.TenantId == tenantId && score.DiagnosticRunId == run.Id &&
                score.DimensionId == request.DimensionId && score.DataSufficiency == "covered"), ct))
            return Conflict(new { message = "Selecione uma dimensão com cobertura em um resultado concluído." });
        var key = $"diagnostic-priority:{tenantId}:{id}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({$"diagnostic-review:{tenantId}:{id}"}, 0))", ct);
        var version = (await PriorityHistory(tenantId, id, ct)).FirstOrDefault()?.Version ?? 0;
        if (version != request.ExpectedVersion) return Conflict(new { message = "A prioridade mudou. Atualize a consulta." });
        var selectionId = Guid.NewGuid();
        var reason = request.Reason.Trim();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.diagnostic_priorities
              (id, tenant_id, diagnostic_id, run_id, dimension_id, version, actor_id, reason)
            VALUES ({selectionId}, {tenantId}, {id}, {request.RunId}, {request.DimensionId}, {version + 1}, {user.UserId}, {reason})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.priority_selected", "diagnostic_priority", selectionId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), $"version:{version + 1}", ct);
        return await Priority(tenantId, id, ct);
    }

    [HttpPost]
    public async Task<ActionResult<DiagnosticDetail>> Create(Guid tenantId, CreateDiagnostic request, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        if (!await EngagementService.CanCreate(db, tenantId, "diagnostics", cancellationToken))
            return StatusCode(403, new { message = "Recurso indisponível ou limite do plano atingido." });
        if (request.PeriodEnd < request.PeriodStart || request.PeriodStart == default)
            return ValidationProblem("Informe um período válido.");
        if (request.UnitId.HasValue && !await db.BusinessUnits.AnyAsync(item => item.TenantId == tenantId && item.Id == request.UnitId, cancellationToken))
            return ValidationProblem("A filial não pertence à empresa.");
        var template = await PublishedTemplates().SingleOrDefaultAsync(item => item.Id == request.TemplateId, cancellationToken);
        if (template is null) return NotFound();
        if (!await db.Set<DiagnosticQuestion>().AnyAsync(item => item.DiagnosticTemplateId == template.Id, cancellationToken))
            return ValidationProblem("O questionário publicado não possui perguntas.");
        var diagnostic = new Diagnostic { TenantId = tenantId, DiagnosticTemplateId = template.Id, UnitId = request.UnitId,
            PeriodStart = request.PeriodStart, PeriodEnd = request.PeriodEnd, StartedByUserId = user.UserId, Status = "draft" };
        db.Add(diagnostic);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.started", "diagnostic", diagnostic.Id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, cancellationToken);
        return await Detail(diagnostic, cancellationToken);
    }

    [HttpPost("{id:guid}/answers/{questionId:guid}")]
    public async Task<ActionResult<DiagnosticDetail>> Answer(Guid tenantId, Guid id, Guid questionId, AnswerDiagnostic request, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        await Lock(tenantId, id, cancellationToken);
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == id, cancellationToken);
        if (diagnostic is null) return NotFound();
        if (diagnostic.Status != "draft") return Conflict(new { message = "O diagnóstico foi encerrado." });
        var question = await db.Set<DiagnosticQuestion>().AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == questionId && item.DiagnosticTemplateId == diagnostic.DiagnosticTemplateId, cancellationToken);
        if (question is null) return NotFound();
        var options = await db.Set<DiagnosticOption>().AsNoTracking().Where(item => item.DiagnosticQuestionId == questionId).ToListAsync(cancellationToken);
        if (options.Count > 0 ? !request.OptionId.HasValue || !options.Any(item => item.Id == request.OptionId) || !string.IsNullOrWhiteSpace(request.Response)
            : request.OptionId.HasValue || string.IsNullOrWhiteSpace(request.Response) || request.Response.Length > 2000)
            return ValidationProblem("Selecione uma opção válida ou informe o texto solicitado.");
        var existing = await db.Set<DiagnosticAnswer>().AsNoTracking().SingleOrDefaultAsync(item =>
            item.TenantId == tenantId && item.DiagnosticId == id && item.DiagnosticQuestionId == questionId, cancellationToken);
        if (existing is null)
            db.Add(new DiagnosticAnswer { TenantId = tenantId, DiagnosticId = id, DiagnosticQuestionId = questionId,
                DiagnosticOptionId = request.OptionId, Response = request.Response?.Trim(), AnsweredByUserId = user.UserId });
        else
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.diagnostic_answers SET "DiagnosticOptionId" = {request.OptionId}, "Response" = {request.Response?.Trim()},
                  "AnsweredByUserId" = {user.UserId} WHERE "TenantId" = {tenantId} AND "Id" = {existing.Id}
                """, cancellationToken);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.answer_saved", "diagnostic", id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), questionId.ToString(), cancellationToken);
        return await Detail(diagnostic, cancellationToken);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<ActionResult<DiagnosticDetail>> Complete(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        await Lock(tenantId, id, cancellationToken);
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == id, cancellationToken);
        if (diagnostic is null) return NotFound();
        if (diagnostic.Status == "completed") return await Detail(diagnostic, cancellationToken);
        if (diagnostic.Status != "draft") return Conflict();
        var detail = await Detail(diagnostic, cancellationToken);
        var missing = detail.Template.Questions.Where(question => !detail.Answers.Any(answer => answer.QuestionId == question.Id)).Select(item => item.Id).ToArray();
        var evidenceMissing = detail.Template.Questions.Where(question => question.EvidenceRequired &&
            !detail.EvidenceQuestionIds.Contains(question.Id)).Select(item => item.Id).ToArray();
        if (missing.Length > 0 || evidenceMissing.Length > 0 || detail.Template.Questions.Count == 0)
            return UnprocessableEntity(new { message = "Complete as respostas e evidências obrigatórias.", missingQuestionIds = missing, missingEvidenceQuestionIds = evidenceMissing });
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.diagnostics SET "Status" = 'completed' WHERE "TenantId" = {tenantId} AND "Id" = {id}
            """, cancellationToken);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.completed", "diagnostic", id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, cancellationToken);
        return detail with { Status = "completed" };
    }

    [HttpPost("{id:guid}/questions/{questionId:guid}/evidence")]
    public async Task<ActionResult<DiagnosticDetail>> AddEvidence(Guid tenantId, Guid id, Guid questionId,
        AddDiagnosticEvidence request, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        await Lock(tenantId, id, cancellationToken);
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == id, cancellationToken);
        if (diagnostic is null) return NotFound();
        if (diagnostic.Status != "draft") return Conflict(new { message = "O diagnóstico foi encerrado." });
        var answer = await db.Set<DiagnosticAnswer>().AsNoTracking().SingleOrDefaultAsync(item =>
            item.TenantId == tenantId && item.DiagnosticId == id && item.DiagnosticQuestionId == questionId, cancellationToken);
        if (answer is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Trim().Length > 2000 ||
            (request.Source is not null && request.Source.Trim().Length > 160) ||
            request.PeriodStart.HasValue != request.PeriodEnd.HasValue || request.PeriodEnd < request.PeriodStart)
            return ValidationProblem("Informe a evidência com até 2.000 caracteres e um período válido, se aplicável.");
        if (request.PreviousEvidenceId.HasValue)
        {
            var previous = await db.Set<DiagnosticEvidence>().AsNoTracking().SingleOrDefaultAsync(item =>
                item.TenantId == tenantId && item.Id == request.PreviousEvidenceId && item.DiagnosticId == id &&
                item.DiagnosticAnswerId == answer.Id, cancellationToken);
            if (previous is null) return NotFound();
            if (await db.Set<DiagnosticEvidence>().AnyAsync(item => item.TenantId == tenantId && item.PreviousEvidenceId == previous.Id, cancellationToken))
                return Conflict(new { message = "A evidência já possui uma revisão posterior." });
        }
        var evidence = new DiagnosticEvidence { TenantId = tenantId, DiagnosticId = id, DiagnosticAnswerId = answer.Id,
            Description = request.Description.Trim(), SourceLabel = string.IsNullOrWhiteSpace(request.Source) ? null : request.Source.Trim(),
            PeriodStart = request.PeriodStart, PeriodEnd = request.PeriodEnd, SubmittedByUserId = user.UserId,
            AnswerFingerprint = Fingerprint(answer.DiagnosticOptionId, answer.Response), PreviousEvidenceId = request.PreviousEvidenceId };
        db.Add(evidence);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.evidence_added", "diagnostic_evidence", evidence.Id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), questionId.ToString(), cancellationToken);
        return await Detail(diagnostic, cancellationToken);
    }

    private IQueryable<DiagnosticTemplate> PublishedTemplates() => db.Set<DiagnosticTemplate>().AsNoTracking()
        .Where(item => item.Status == "published" && item.SegmentId == null &&
            db.Set<MethodologyVersion>().Any(version => version.Id == item.MethodologyVersionId && version.Status == "published"));

    private async Task<DiagnosticTemplateDto> TemplateDto(DiagnosticTemplate template, CancellationToken cancellationToken)
    {
        var dimensions = await (from mapping in db.Set<MethodologyDimension>().AsNoTracking()
            join dimension in db.Set<Dimension>().AsNoTracking() on mapping.DimensionId equals dimension.Id
            where mapping.MethodologyVersionId == template.MethodologyVersionId
            orderby mapping.Position
            select new DiagnosticDimensionDto(dimension.Id, dimension.Name, mapping.Position)).ToListAsync(cancellationToken);
        var questions = await (from question in db.Set<DiagnosticQuestion>().AsNoTracking()
            join dimension in db.Set<Dimension>().AsNoTracking() on question.DimensionId equals dimension.Id
            where question.DiagnosticTemplateId == template.Id
            orderby question.Position
            select new { question.Id, question.Prompt, question.EvidenceRequired, DimensionId = dimension.Id, Dimension = dimension.Name }).ToListAsync(cancellationToken);
        var ids = questions.Select(item => item.Id).ToArray();
        var options = await db.Set<DiagnosticOption>().AsNoTracking().Where(item => ids.Contains(item.DiagnosticQuestionId))
            .OrderBy(item => item.Position).Select(item => new { item.Id, item.DiagnosticQuestionId, item.Text }).ToListAsync(cancellationToken);
        return new DiagnosticTemplateDto(template.Id, template.Name, template.Version, dimensions, questions.Select(question =>
            new DiagnosticQuestionDto(question.Id, question.DimensionId, question.Dimension, question.Prompt, question.EvidenceRequired,
                options.Where(option => option.DiagnosticQuestionId == question.Id).Select(option => new DiagnosticOptionDto(option.Id, option.Text)).ToList())).ToList());
    }

    private async Task<Diagnostic?> Visible(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, cancellationToken);
        var global = IsGlobal(membership);
        var units = membership.UnitScopes.Select(item => item.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == id &&
            (global || (item.UnitId.HasValue && units.Contains(item.UnitId.Value))), cancellationToken);
    }

    internal async Task<DiagnosticDetail> Detail(Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        var template = await db.Set<DiagnosticTemplate>().AsNoTracking().SingleAsync(item => item.Id == diagnostic.DiagnosticTemplateId, cancellationToken);
        var answers = await db.Set<DiagnosticAnswer>().AsNoTracking().Where(item => item.TenantId == diagnostic.TenantId && item.DiagnosticId == diagnostic.Id)
            .Select(item => new DiagnosticAnswerDto(item.DiagnosticQuestionId, item.DiagnosticOptionId, item.Response)).ToListAsync(cancellationToken);
        var answerIds = db.Set<DiagnosticAnswer>().Where(item => item.TenantId == diagnostic.TenantId && item.DiagnosticId == diagnostic.Id);
        var records = await (from item in db.Set<DiagnosticEvidence>().AsNoTracking()
            join answer in answerIds on item.DiagnosticAnswerId equals (Guid?)answer.Id
            where item.TenantId == diagnostic.TenantId && item.DiagnosticId == diagnostic.Id
            orderby item.CreatedAt descending
            select new { item.Id, QuestionId = answer.DiagnosticQuestionId, item.Description, item.SourceLabel,
                item.PeriodStart, item.PeriodEnd, item.SubmittedByUserId, item.CreatedAt, item.AnswerFingerprint, item.PreviousEvidenceId }).ToListAsync(cancellationToken);
        var superseded = records.Where(item => item.PreviousEvidenceId.HasValue).Select(item => item.PreviousEvidenceId!.Value).ToHashSet();
        var evidence = records.Select(item =>
        {
            var answer = answers.SingleOrDefault(entry => entry.QuestionId == item.QuestionId);
            var current = answer is not null && item.AnswerFingerprint == Fingerprint(answer.OptionId, answer.Response);
            return new DiagnosticEvidenceDto(item.Id, item.QuestionId, item.Description, item.SourceLabel, item.PeriodStart,
                item.PeriodEnd, item.SubmittedByUserId, item.CreatedAt, current, item.PreviousEvidenceId, superseded.Contains(item.Id));
        }).ToList();
        var questionnaire = await TemplateDto(template, cancellationToken);
        var next = questionnaire.Questions.FirstOrDefault(question => !answers.Any(answer => answer.QuestionId == question.Id));
        var dimensions = questionnaire.Dimensions.Select(dimension =>
        {
            var questions = questionnaire.Questions.Where(question => question.DimensionId == dimension.Id).ToList();
            var answered = questions.Count(question => answers.Any(answer => answer.QuestionId == question.Id));
            var missingEvidence = questions.Count(question => question.EvidenceRequired &&
                !evidence.Any(item => item.QuestionId == question.Id && item.IsCurrentAnswer && !item.IsSuperseded));
            var status = questions.Count == 0 ? "no_questions" : answered == 0 ? "pending" :
                answered < questions.Count ? "in_progress" : "answered";
            return new DiagnosticDimensionProgress(dimension.Id, dimension.Name, status, questions.Count, answered, missingEvidence);
        }).ToList();
        return new DiagnosticDetail(diagnostic.Id, diagnostic.UnitId, diagnostic.PeriodStart, diagnostic.PeriodEnd, diagnostic.Status,
            questionnaire, answers, evidence.Where(item => item.IsCurrentAnswer && !item.IsSuperseded).Select(item => item.QuestionId).Distinct().ToList(),
            new DiagnosticProgress(answers.Count, questionnaire.Questions.Count, next?.Id), evidence, dimensions);
    }

    private Task Lock(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var key = $"diagnostic:{tenantId}:{id}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", cancellationToken);
    }

    internal static string Fingerprint(Guid? optionId, string? response) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { optionId, response }))));

    private static bool IsGlobal(Membership membership) => membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
}

public sealed record CreateDiagnostic(Guid TemplateId, Guid? UnitId, DateOnly PeriodStart, DateOnly PeriodEnd);
public sealed record AnswerDiagnostic(Guid? OptionId, string? Response);
public sealed record AddDiagnosticEvidence(string Description, string? Source, DateOnly? PeriodStart, DateOnly? PeriodEnd, Guid? PreviousEvidenceId = null);
public sealed record DiagnosticEvidenceDto(Guid Id, Guid QuestionId, string Description, string? Source, DateOnly? PeriodStart,
    DateOnly? PeriodEnd, Guid SubmittedByUserId, DateTimeOffset CreatedAt, bool IsCurrentAnswer, Guid? PreviousEvidenceId, bool IsSuperseded);
public sealed record DiagnosticOptionDto(Guid Id, string Text);
public sealed record DiagnosticDimensionDto(Guid Id, string Name, int Position);
public sealed record DiagnosticQuestionDto(Guid Id, Guid DimensionId, string Dimension, string Prompt, bool EvidenceRequired, IReadOnlyList<DiagnosticOptionDto> Options);
public sealed record DiagnosticTemplateDto(Guid Id, string Name, int Version, IReadOnlyList<DiagnosticDimensionDto> Dimensions, IReadOnlyList<DiagnosticQuestionDto> Questions);
public sealed record DiagnosticSummary(Guid Id, Guid TemplateId, Guid? UnitId, DateOnly PeriodStart, DateOnly PeriodEnd, string Status);
public sealed record DiagnosticAnswerDto(Guid QuestionId, Guid? OptionId, string? Response);
public sealed record DiagnosticProgress(int Answered, int Total, Guid? NextQuestionId);
public sealed record DiagnosticDimensionProgress(Guid Id, string Name, string Status, int Questions, int Answered, int MissingEvidence);
public sealed record DiagnosticDetail(Guid Id, Guid? UnitId, DateOnly PeriodStart, DateOnly PeriodEnd, string Status,
    DiagnosticTemplateDto Template, IReadOnlyList<DiagnosticAnswerDto> Answers, IReadOnlyList<Guid> EvidenceQuestionIds,
    DiagnosticProgress Progress, IReadOnlyList<DiagnosticEvidenceDto> Evidence, IReadOnlyList<DiagnosticDimensionProgress> Dimensions);

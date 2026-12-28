using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/coach")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CoachController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<bool> Allowed(Guid tenant, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenant, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return false; }
        return await EngagementService.FeatureAllowed(db, tenant, "ai_coach", ct, true);
    }

    private Task<List<CoachPriority>> Priority(Guid tenant, Guid diagnostic, Guid run, CancellationToken ct) =>
        db.Database.SqlQuery<CoachPriority>($"""
            SELECT version AS "Version", dimension_id AS "DimensionId" FROM hub_client.diagnostic_priorities
            WHERE tenant_id = {tenant} AND diagnostic_id = {diagnostic} AND run_id = {run}
            ORDER BY version DESC LIMIT 1
            """).ToListAsync(ct);

    [HttpPost("runs")]
    public async Task<IActionResult> RequestAnalysis(Guid tenantId, RequestCoach input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId &&
            x.Id == input.DiagnosticId && x.Status == "completed", ct);
        if (diagnostic is null) return NotFound();
        if (!await db.Set<DiagnosticRun>().AnyAsync(x => x.TenantId == tenantId && x.Id == input.DiagnosticRunId &&
            x.DiagnosticId == diagnostic.Id && x.Status == "completed", ct)) return ValidationProblem("Resultado de origem indisponível.");
        var priority = (await Priority(tenantId, diagnostic.Id, input.DiagnosticRunId, ct)).FirstOrDefault();
        var source = new CoachSource(diagnostic.Id, input.DiagnosticRunId, diagnostic.PeriodStart, diagnostic.PeriodEnd,
            priority?.Version, priority?.DimensionId);
        var run = new AiRun { TenantId = tenantId, DiagnosticId = diagnostic.Id, RequestedByUserId = user.UserId,
            Status = "queued", ModelReference = CoachContract.Version, SourceReferences = JsonSerializer.Serialize(source) };
        db.Add(run);
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.coach_jobs (id, tenant_id, run_id, actor_id, diagnostic_run_id, status)
            VALUES ({Guid.NewGuid()}, {tenantId}, {run.Id}, {user.UserId}, {input.DiagnosticRunId}, 'queued')
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "coach.requested", "ai_run", run.Id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), CoachContract.Version, ct);
        return Ok(new { run.Id, run.Status });
    }

    [HttpGet("runs")]
    public async Task<ActionResult<List<CoachRunView>>> List(Guid tenantId, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        var runs = await db.Set<AiRun>().AsNoTracking().Where(x => x.TenantId == tenantId && x.ModelReference == CoachContract.Version)
            .OrderByDescending(x => x.CreatedAt).Take(50).ToListAsync(ct);
        var result = new List<CoachRunView>();
        foreach (var run in runs)
        {
            var rows = await db.Database.SqlQuery<string>($"""
                SELECT result::text AS "Value" FROM hub_client.coach_results WHERE tenant_id = {tenantId} AND run_id = {run.Id}
                """).ToListAsync(ct);
            var drafts = await db.Set<AiDraft>().AsNoTracking().Where(x => x.TenantId == tenantId && x.AiRunId == run.Id).ToListAsync(ct);
            var views = new List<CoachDraftView>();
            foreach (var draft in drafts)
            {
                var application = (await db.Database.SqlQuery<Guid>($"""
                    SELECT resource_id AS "Value" FROM hub_client.coach_applications WHERE tenant_id = {tenantId} AND draft_id = {draft.Id}
                    """).ToListAsync(ct)).Select(x => (Guid?)x).FirstOrDefault();
                var review = (await db.Database.SqlQuery<CoachReviewView>($"""
                    SELECT actor_id AS "ActorId", decision AS "Decision", reason AS "Reason", created_at AS "CreatedAt"
                    FROM hub_client.coach_reviews WHERE tenant_id = {tenantId} AND draft_id = {draft.Id}
                    """).ToListAsync(ct)).FirstOrDefault();
                views.Add(new CoachDraftView(draft.Id, draft.Kind, JsonSerializer.Deserialize<CoachSuggestion>(draft.Content!),
                    draft.Decision, review, application));
            }
            result.Add(new CoachRunView(run.Id, run.DiagnosticId, run.Status, run.CreatedAt,
                run.SourceReferences is null ? null : JsonSerializer.Deserialize<CoachSource>(run.SourceReferences),
                rows.Count == 0 ? null : JsonSerializer.Deserialize<CoachResult>(rows[0]), views));
        }
        return result;
    }

    [HttpPost("drafts/{id:guid}/review")]
    public async Task<IActionResult> Review(Guid tenantId, Guid id, ReviewCoach input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (input.Decision is not ("approved" or "rejected" or "revision") || string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Trim().Length > 2000)
            return ValidationProblem("Informe decisão e justificativa.");
        await Lock(tenantId, id, ct);
        var draft = await db.Set<AiDraft>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);
        if (draft is null) return NotFound();
        if (draft.Decision is not null) return Conflict(new { message = "Sugestão já revisada." });
        if (!await db.Set<AiRun>().AnyAsync(x => x.TenantId == tenantId && x.Id == draft.AiRunId && x.Status == "completed", ct)) return Conflict();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.ai_drafts SET "Decision" = {input.Decision}, "ReviewedByUserId" = {user.UserId}, "ReviewedAt" = now()
            WHERE "TenantId" = {tenantId} AND "Id" = {id}
            """, ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.coach_reviews (tenant_id, draft_id, actor_id, decision, reason)
            VALUES ({tenantId}, {id}, {user.UserId}, {input.Decision}, {input.Reason.Trim()})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "coach.reviewed", "ai_draft", id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), input.Decision, ct);
        return NoContent();
    }

    [HttpPost("drafts/{id:guid}/apply")]
    public async Task<ActionResult<Guid>> Apply(Guid tenantId, Guid id, ApplyCoach input, CancellationToken ct)
    {
        if (!await Allowed(tenantId, ct)) return StatusCode(403);
        if (input.PeriodStart == default || input.DueOn < input.PeriodStart) return ValidationProblem("Informe um período válido.");
        await Lock(tenantId, id, ct);
        var draft = await db.Set<AiDraft>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);
        if (draft is null) return NotFound();
        if (draft.Decision != "approved" || draft.Kind is not ("goal" or "diagnostic" or "plan" or "task" or "notification") || draft.Content is null)
            return Conflict(new { message = "Aprovação necessária." });
        var existing = await db.Database.SqlQuery<Guid>($"""
            SELECT resource_id AS "Value" FROM hub_client.coach_applications WHERE tenant_id = {tenantId} AND draft_id = {id}
            """).ToListAsync(ct);
        if (existing.Count > 0) return existing[0];
        var suggestion = JsonSerializer.Deserialize<CoachSuggestion>(draft.Content);
        var run = await db.Set<AiRun>().AsNoTracking().SingleAsync(x => x.TenantId == tenantId && x.Id == draft.AiRunId, ct);
        var source = run.SourceReferences is null ? null : JsonSerializer.Deserialize<CoachSource>(run.SourceReferences);
        if (suggestion is null || source?.DiagnosticId is not Guid diagnosticId || source.DimensionId != suggestion.DimensionId ||
            source.PriorityVersion != suggestion.PriorityVersion || run.Status != "completed") return Conflict();
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleAsync(x => x.TenantId == tenantId && x.Id == diagnosticId, ct);
        var title = suggestion.Title.Length > 160 ? suggestion.Title[..160] : suggestion.Title;
        Guid resourceId;
        if (draft.Kind == "goal")
        {
            var goal = new Goal { TenantId = tenantId, UnitId = diagnostic.UnitId, DiagnosticId = diagnosticId,
                DimensionId = suggestion.DimensionId, Title = title, PeriodStart = input.PeriodStart,
                DueOn = input.DueOn, ResponsibleUserId = user.UserId, Status = "active" };
            db.Add(goal);
            await db.SaveChangesAsync(ct);
            resourceId = goal.Id;
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_client.diagnostic_goal_links (tenant_id, goal_id, diagnostic_id, priority_version, actor_id)
                VALUES ({tenantId}, {goal.Id}, {diagnosticId}, {suggestion.PriorityVersion}, {user.UserId})
                """, ct);
        }
        else if (draft.Kind == "diagnostic")
        {
            if (!await EngagementService.CanCreate(db, tenantId, "diagnostics", ct)) return StatusCode(403);
            var next = new Diagnostic { TenantId = tenantId, UnitId = diagnostic.UnitId,
                DiagnosticTemplateId = diagnostic.DiagnosticTemplateId, StartedByUserId = user.UserId,
                PeriodStart = input.PeriodStart, PeriodEnd = input.DueOn, Status = "draft" };
            db.Add(next);
            await db.SaveChangesAsync(ct);
            resourceId = next.Id;
        }
        else if (draft.Kind == "plan")
        {
            if (!await EngagementService.CanCreate(db, tenantId, "action_plans", ct)) return StatusCode(403);
            var plan = new ActionPlan { TenantId = tenantId, UnitId = diagnostic.UnitId, DiagnosticId = diagnosticId,
                OwnerUserId = user.UserId, Title = title, Status = "draft" };
            db.Add(plan);
            await db.SaveChangesAsync(ct);
            resourceId = plan.Id;
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_client.plan_execution_context (tenant_id, plan_id, diagnostic_id, priority_version, actor_id)
                VALUES ({tenantId}, {plan.Id}, {diagnosticId}, {suggestion.PriorityVersion}, {user.UserId})
                """, ct);
        }
        else if (draft.Kind == "task")
        {
            if (!input.PlanId.HasValue || !await db.Set<ActionPlan>().AnyAsync(x => x.TenantId == tenantId &&
                x.Id == input.PlanId && x.DiagnosticId == diagnosticId && x.Status == "active", ct))
                return ValidationProblem("Selecione um plano ativo deste diagnóstico.");
            var task = new ActionItem { TenantId = tenantId, ActionPlanId = input.PlanId.Value, DimensionId = suggestion.DimensionId,
                AssigneeUserId = user.UserId, Title = title, Status = "active",
                DueAt = new DateTimeOffset(input.DueOn.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) };
            db.Add(task);
            await db.SaveChangesAsync(ct);
            resourceId = task.Id;
        }
        else
        {
            var notice = new Notification { TenantId = tenantId, RecipientUserId = user.UserId,
                Title = title, Body = "Lembrete aprovado no ICF Coach." };
            db.Add(notice);
            db.Add(new NotificationDelivery { TenantId = tenantId, NotificationId = notice.Id, Channel = "in_app", Status = "pending" });
            await db.SaveChangesAsync(ct);
            resourceId = notice.Id;
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO hub_client.notification_action_links (tenant_id, notification_id, diagnostic_id, action_id)
                VALUES ({tenantId}, {notice.Id}, {diagnosticId}, NULL)
                """, ct);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.coach_applications (tenant_id, draft_id, resource_id, resource_kind, actor_id)
            VALUES ({tenantId}, {id}, {resourceId}, {draft.Kind}, {user.UserId})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "coach.applied", draft.Kind, resourceId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), id.ToString(), ct);
        return resourceId;
    }

    private Task<int> Lock(Guid tenant, Guid id, CancellationToken ct)
    {
        var key = $"coach-draft:{tenant}:{id}";
        return db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
    }
}

public sealed record RequestCoach(Guid DiagnosticId, Guid DiagnosticRunId);
public sealed record CoachPriority(int Version, Guid DimensionId);
public sealed record ReviewCoach(string Decision, string Reason);
public sealed record ApplyCoach(DateOnly PeriodStart, DateOnly DueOn, Guid? PlanId = null);
public sealed record CoachReviewView(Guid ActorId, string Decision, string Reason, DateTimeOffset CreatedAt);
public sealed record CoachDraftView(Guid Id, string Kind, CoachSuggestion? Content, string? Decision, CoachReviewView? Review, Guid? ResourceId);
public sealed record CoachRunView(Guid Id, Guid? DiagnosticId, string Status, DateTimeOffset CreatedAt, CoachSource? Source,
    CoachResult? Result, IReadOnlyList<CoachDraftView> Drafts);

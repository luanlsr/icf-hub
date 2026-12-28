using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

// Local, extractive MVP contract. No external model or customer data transfer.
public static class CoachContract
{
    public const string Version = "coverage-summary-v1";
    public static CoachResult Describe(CoachSource source, IReadOnlyList<CoachDimension> dimensions)
    {
        var limitations = new List<string> { "Resumo operacional provisório. Não calcula maturidade, performance ou confiança estatística." };
        if (dimensions.Count == 0 || dimensions.Any(x => x.State != "covered"))
            limitations.Add("Há cobertura insuficiente. Complemente respostas e evidências ou consulte a equipe.");
        var selected = dimensions.FirstOrDefault(x => x.Id == source.DimensionId && x.State == "covered");
        var suggestion = selected is not null && source.PriorityVersion.HasValue
            ? new CoachSuggestion("Acompanhar a prioridade de " + selected.Name, selected.Id, source.PriorityVersion.Value) : null;
        return new CoachResult(Version, source, dimensions, limitations, suggestion);
    }
}

public sealed record CoachSource(Guid DiagnosticId, Guid DiagnosticRunId, DateOnly PeriodStart, DateOnly PeriodEnd,
    int? PriorityVersion, Guid? DimensionId, string Purpose = "diagnostic-review");
public sealed record CoachDimension(Guid Id, string Name, string State, int Questions, int Answered, int MissingEvidence);
public sealed record CoachSuggestion(string Title, Guid DimensionId, int PriorityVersion);
public sealed record CoachResult(string Version, CoachSource Source, IReadOnlyList<CoachDimension> Dimensions,
    IReadOnlyList<string> Limitations, CoachSuggestion? Suggestion);
public sealed record CoachClaim(Guid TenantId, Guid RunId, Guid ActorId, Guid JobId, Guid Token);

public static class CoachQueue
{
    public static async Task<CoachClaim?> Claim(AppDbContext db, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlRawAsync("SELECT set_config('app.tenant_id', '', true), set_config('app.ai_worker', 'on', true)", ct);
        var token = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.coach_jobs SET status = 'running', attempts = attempts + 1,
              lease_token = {token}, lease_until = now() + interval '5 minutes'
            WHERE id = (SELECT id FROM hub_client.coach_jobs WHERE status = 'queued'
              OR (status = 'running' AND lease_until < now()) ORDER BY created_at FOR UPDATE SKIP LOCKED LIMIT 1)
            """, ct);
        var claim = (await db.Database.SqlQuery<CoachClaim>($"""
            SELECT tenant_id AS "TenantId", run_id AS "RunId", actor_id AS "ActorId", id AS "JobId", lease_token AS "Token"
            FROM hub_client.coach_jobs WHERE lease_token = {token}
            """).ToListAsync(ct)).SingleOrDefault();
        await tx.CommitAsync(ct);
        return claim;
    }
    public static Task<List<Guid>> Lock(AppDbContext db, CoachClaim claim, CancellationToken ct) =>
        db.Database.SqlQuery<Guid>($"""
            SELECT id AS "Value" FROM hub_client.coach_jobs WHERE tenant_id = {claim.TenantId}
              AND id = {claim.JobId} AND lease_token = {claim.Token} AND status = 'running' FOR UPDATE
            """).ToListAsync(ct);
    public static Task<int> Finish(AppDbContext db, CoachClaim claim, string status, CancellationToken ct) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.coach_jobs SET status = {status}, lease_token = NULL, lease_until = NULL
            WHERE tenant_id = {claim.TenantId} AND id = {claim.JobId} AND lease_token = {claim.Token}
            """, ct);
}

public sealed class CoachProcessor(AppDbContext db, AccessService access, AuditService audit)
{
    public async Task Process(CoachClaim claim, CancellationToken ct)
    {
        await access.RequireTenantManagerAsync(claim.TenantId, claim.ActorId, ct);
        if (!await EngagementService.FeatureAllowed(db, claim.TenantId, "ai_coach", ct, true))
            throw new UnauthorizedAccessException();
        var run = await db.Set<AiRun>().AsNoTracking().SingleAsync(x => x.TenantId == claim.TenantId && x.Id == claim.RunId, ct);
        if (run.ModelReference != CoachContract.Version || run.SourceReferences is null) throw new InvalidOperationException();
        var source = JsonSerializer.Deserialize<CoachSource>(run.SourceReferences) ?? throw new InvalidOperationException();
        if(source.Purpose!="diagnostic-review" || !await db.Set<DiagnosticRun>().AnyAsync(x=>x.TenantId==claim.TenantId &&
            x.Id==source.DiagnosticRunId && x.DiagnosticId==source.DiagnosticId && x.Status=="completed",ct) ||
            !await db.Set<Diagnostic>().AnyAsync(x=>x.TenantId==claim.TenantId && x.Id==source.DiagnosticId &&
              x.Status=="completed" && x.PeriodStart==source.PeriodStart && x.PeriodEnd==source.PeriodEnd,ct))
            throw new UnauthorizedAccessException();
        var scores = await (from s in db.Set<DimensionScore>().AsNoTracking()
            join d in db.Set<Dimension>() on s.DimensionId equals d.Id
            where s.TenantId == claim.TenantId && s.DiagnosticRunId == source.DiagnosticRunId
            select new { s.DimensionId, d.Name, s.DataSufficiency, s.Explanation }).ToListAsync(ct);
        var dimensions = scores.Select(s => {
            var coverage = JsonSerializer.Deserialize<CoverageExplanation>(s.Explanation) ?? throw new InvalidOperationException();
            return new CoachDimension(s.DimensionId, s.Name, s.DataSufficiency, coverage.Questions, coverage.Answered, coverage.MissingEvidence);
        }).ToList();
        var result = CoachContract.Describe(source, dimensions);
        var json = JsonSerializer.Serialize(result);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.coach_results (tenant_id, run_id, result) VALUES ({claim.TenantId}, {claim.RunId}, CAST({json} AS jsonb))
            """, ct);
        if (result.Suggestion is not null)
        {
            foreach (var kind in new[] { "goal", "diagnostic", "plan", "task", "notification" })
                db.Add(new AiDraft { TenantId = claim.TenantId, AiRunId = claim.RunId, Kind = kind,
                    Content = JsonSerializer.Serialize(result.Suggestion with { Title = kind switch {
                        "diagnostic" => "Reavaliar a prioridade de " + dimensions.Single(x => x.Id == result.Suggestion.DimensionId).Name,
                        "plan" => "Planejar a prioridade de " + dimensions.Single(x => x.Id == result.Suggestion.DimensionId).Name,
                        "task" => "Executar acompanhamento de " + dimensions.Single(x => x.Id == result.Suggestion.DimensionId).Name,
                        "notification" => "Lembrete sobre " + dimensions.Single(x => x.Id == result.Suggestion.DimensionId).Name,
                        _ => result.Suggestion.Title
                    } }) });
            await db.SaveChangesAsync(ct);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.ai_runs SET "Status" = 'completed', "CompletedAt" = now()
            WHERE "TenantId" = {claim.TenantId} AND "Id" = {claim.RunId}
            """, ct);
        await audit.RecordAsync(claim.TenantId, claim.ActorId, "coach.completed", "ai_run", claim.RunId.ToString(),
            new AuditRequestContext(null, null, claim.JobId.ToString()), CoachContract.Version, ct);
    }
}

public sealed class CoachWorker(IServiceScopeFactory scopes, ILogger<CoachWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                CoachClaim? claim;
                await using (var scope = scopes.CreateAsyncScope())
                    claim = await CoachQueue.Claim(scope.ServiceProvider.GetRequiredService<AppDbContext>(), stoppingToken);
                if (claim is null) await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                else await Process(claim, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception error)
            {
                logger.LogWarning("Falha na fila do Coach. Tipo {ErrorType}.", error.GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
    private async Task Process(CoachClaim claim, CancellationToken ct)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<AppDbContext>();
            await using var data = services.GetRequiredService<IRequestDataScope>();
            await data.BeginAsync(claim.TenantId, claim.ActorId, ct);
            if ((await CoachQueue.Lock(db, claim, ct)).Count == 0) return;
            await services.GetRequiredService<CoachProcessor>().Process(claim, ct);
            await CoachQueue.Finish(db, claim, "completed", ct);
            await data.CommitAsync(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception error)
        {
            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<AppDbContext>();
            await using var data = services.GetRequiredService<IRequestDataScope>();
            await data.BeginAsync(claim.TenantId, claim.ActorId, ct);
            if ((await CoachQueue.Lock(db, claim, ct)).Count == 0) return;
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.ai_runs SET "Status" = 'failed' WHERE "TenantId" = {claim.TenantId} AND "Id" = {claim.RunId}
                """, ct);
            await CoachQueue.Finish(db, claim, "failed", ct);
            await data.CommitAsync(ct);
            logger.LogWarning("Coach não processado. Tipo {ErrorType}.", error.GetType().Name);
        }
    }
}

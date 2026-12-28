using IcfHub.Domain;
using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/management/work-intelligence")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class WorkIntelligenceController(AppDbContext db, ICurrentUserContext user) : ControllerBase
{
    private Task<bool> Can(Guid org, string cap, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"SELECT hub_management.work_can({org},{cap}) AS \"Value\"").SingleAsync(ct);
    private async Task<ClientAccount?> Account(Guid tenant, CancellationToken ct)
    {
        var account = await PortfolioScope.Resolve(db, tenant, ct);
        if (account is null || !await Can(account.OrganizationId, "work.read", ct)) return null;
        return await db.Database.SqlQuery<bool>($"SELECT hub_management.work_scope({account.OrganizationId},{account.Id}) AS \"Value\"").SingleAsync(ct)
            ? account : null;
    }
    private Task<int> Event(Guid org, Guid id, string kind, CancellationToken ct) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_events (id,organization_id,actor_id,resource_id,kind,detail)
          VALUES ({Guid.NewGuid()},{org},{user.UserId},{id},{kind},jsonb_build_object())
          """, ct);

    [HttpGet("options"), ManagementAccess]
    public async Task<IActionResult> Options(Guid tenantId, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null) return StatusCode(403);
        var diagnostics = await db.Set<Diagnostic>().AsNoTracking().Where(x => x.TenantId == tenantId && x.Status == "completed")
            .OrderByDescending(x => x.CreatedAt).Take(200).ToListAsync(ct);
        var templateIds = diagnostics.Select(x => x.DiagnosticTemplateId).Distinct().ToArray();
        var templates = await db.Set<DiagnosticTemplate>().AsNoTracking().Where(x => templateIds.Contains(x.Id)).ToListAsync(ct);
        var versions = templates.Select(x => x.MethodologyVersionId).Distinct().ToArray();
        var dimensions = await (from d in db.Set<Dimension>() join m in db.Set<MethodologyDimension>() on d.Id equals m.DimensionId
            where versions.Contains(m.MethodologyVersionId) select new { d.Id, d.Name, m.MethodologyVersionId }).ToListAsync(ct);
        var ids = diagnostics.Select(x => x.Id).ToArray();
        var goals = await db.Set<Goal>().AsNoTracking().Where(x => x.TenantId == tenantId && x.DiagnosticId.HasValue && ids.Contains(x.DiagnosticId.Value))
            .Select(x => new { x.Id, x.DiagnosticId, x.DimensionId, x.Title }).ToListAsync(ct);
        var plans = await db.Set<ActionPlan>().AsNoTracking().Where(x => x.TenantId == tenantId && x.DiagnosticId.HasValue && ids.Contains(x.DiagnosticId.Value))
            .Select(x => new { x.Id, x.DiagnosticId, x.GoalId, x.Title }).ToListAsync(ct);
        var metrics = await db.Set<MetricDefinition>().AsNoTracking().Where(x => x.TenantId == tenantId)
            .Select(x => new { x.Id, x.DimensionId, x.Name, x.Unit }).ToListAsync(ct);
        return Ok(new { diagnostics = diagnostics.Select(d => new { d.Id, d.UnitId, d.PeriodStart, d.PeriodEnd,
            template = templates.First(t => t.Id == d.DiagnosticTemplateId) }), dimensions, goals, plans, metrics });
    }

    [HttpGet("links"), ManagementAccess]
    public async Task<IActionResult> Links(Guid tenantId, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null) return StatusCode(403);
        return Ok(await db.Database.SqlQuery<WorkIntelLink>($"""
          SELECT id AS "Id", project_id AS "ProjectId", task_id AS "TaskId", diagnostic_id AS "DiagnosticId",
            template_id AS "TemplateId", template_version AS "TemplateVersion", review_id AS "ReviewId",
            unit_id AS "UnitId", dimension_id AS "DimensionId", goal_id AS "GoalId", plan_id AS "PlanId",
            metric_id AS "MetricId", actor_id AS "ActorId", created_at AS "CreatedAt", revoked_at AS "RevokedAt"
          FROM hub_management.work_intelligence_links WHERE tenant_id = {tenantId} AND organization_id = {account.OrganizationId}
          ORDER BY created_at DESC LIMIT 500
          """).ToListAsync(ct));
    }

    [HttpPost("links"), ManagementAccess]
    public async Task<IActionResult> Link(Guid tenantId, WorkIntelInput input, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null || !await Can(account.OrganizationId, "work.write", ct)) return StatusCode(403);
        var org = account.OrganizationId;
        var key = $"work-intel:{org}:{input.ProjectId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))", ct);
        if (!await db.Set<Project>().AnyAsync(x => x.OrganizationId == org && x.Id == input.ProjectId && x.ClientAccountId == account.Id, ct))
            return NotFound();
        if (input.TaskId.HasValue && !await db.Set<WorkTask>().AnyAsync(x => x.OrganizationId == org && x.Id == input.TaskId && x.ProjectId == input.ProjectId, ct))
            return NotFound();
        var diagnostic = await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x =>
            x.TenantId == tenantId && x.Id == input.DiagnosticId && x.Status == "completed", ct);
        if (diagnostic is null) return NotFound();
        var template = await db.Set<DiagnosticTemplate>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == diagnostic.DiagnosticTemplateId, ct);
        if (template is null) return NotFound();
        if (input.DimensionId.HasValue && !await db.Set<MethodologyDimension>().AnyAsync(x =>
            x.MethodologyVersionId == template.MethodologyVersionId && x.DimensionId == input.DimensionId, ct)) return BadRequest();
        if (input.GoalId.HasValue && !await db.Set<Goal>().AnyAsync(x => x.TenantId == tenantId && x.Id == input.GoalId &&
            x.DiagnosticId == diagnostic.Id && x.UnitId == diagnostic.UnitId && (!input.DimensionId.HasValue || x.DimensionId == input.DimensionId), ct)) return BadRequest();
        if (input.PlanId.HasValue && !await db.Set<ActionPlan>().AnyAsync(x => x.TenantId == tenantId && x.Id == input.PlanId &&
            x.DiagnosticId == diagnostic.Id && x.UnitId == diagnostic.UnitId && (!input.GoalId.HasValue || x.GoalId == input.GoalId), ct)) return BadRequest();
        if (input.MetricId.HasValue && !await db.Set<MetricDefinition>().AnyAsync(x => x.TenantId == tenantId && x.Id == input.MetricId &&
            (!input.DimensionId.HasValue || x.DimensionId == input.DimensionId), ct)) return BadRequest();
        var review = (await db.Database.SqlQuery<Guid?>($"""
          SELECT CASE WHEN decision='approved' THEN id ELSE NULL END AS "Value" FROM hub_client.diagnostic_review_versions
          WHERE tenant_id = {tenantId} AND diagnostic_id = {diagnostic.Id} ORDER BY version DESC LIMIT 1
          """).ToListAsync(ct)).FirstOrDefault();
        var id = Guid.NewGuid();
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.work_intelligence_links
            (id,organization_id,account_id,tenant_id,project_id,task_id,diagnostic_id,template_id,template_version,review_id,
             unit_id,dimension_id,goal_id,plan_id,metric_id,actor_id)
          SELECT {id},{org},{account.Id},{tenantId},{input.ProjectId},CAST({input.TaskId} AS uuid),{diagnostic.Id},{template.Id},
            {template.Version},CAST({review} AS uuid),CAST({diagnostic.UnitId} AS uuid),CAST({input.DimensionId} AS uuid),
            CAST({input.GoalId} AS uuid),CAST({input.PlanId} AS uuid),CAST({input.MetricId} AS uuid),{user.UserId}
          WHERE NOT EXISTS (SELECT 1 FROM hub_management.work_intelligence_links WHERE organization_id = {org}
            AND project_id = {input.ProjectId} AND task_id IS NOT DISTINCT FROM CAST({input.TaskId} AS uuid)
            AND diagnostic_id = {diagnostic.Id} AND dimension_id IS NOT DISTINCT FROM CAST({input.DimensionId} AS uuid)
            AND goal_id IS NOT DISTINCT FROM CAST({input.GoalId} AS uuid) AND plan_id IS NOT DISTINCT FROM CAST({input.PlanId} AS uuid)
            AND metric_id IS NOT DISTINCT FROM CAST({input.MetricId} AS uuid) AND revoked_at IS NULL)
          """, ct);
        if (n == 0) return Conflict();
        await Event(org, id, "intelligence.linked", ct); return Ok(new { id });
    }

    [HttpPost("links/{id:guid}/revoke"), ManagementAccess]
    public async Task<IActionResult> Revoke(Guid tenantId, Guid id, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null || !await Can(account.OrganizationId, "work.write", ct)) return StatusCode(403);
        var n = await db.Database.ExecuteSqlInterpolatedAsync($"""
          UPDATE hub_management.work_intelligence_links SET revoked_at = now(), revoked_by = {user.UserId}
          WHERE id = {id} AND tenant_id = {tenantId} AND organization_id = {account.OrganizationId} AND revoked_at IS NULL
          """, ct);
        if (n == 0) return Conflict();
        await Event(account.OrganizationId, id, "intelligence.revoked", ct); return NoContent();
    }

    [HttpGet("results"), ManagementAccess]
    public async Task<IActionResult> Results(Guid tenantId, Guid linkId, DateOnly start, DateOnly end, CancellationToken ct)
    {
        var account = await Account(tenantId, ct);
        if (account is null) return StatusCode(403);
        if (end < start) return BadRequest();
        var link = (await db.Database.SqlQuery<WorkIntelLink>($"""
          SELECT id AS "Id", project_id AS "ProjectId", task_id AS "TaskId", diagnostic_id AS "DiagnosticId",
            template_id AS "TemplateId", template_version AS "TemplateVersion", review_id AS "ReviewId",
            unit_id AS "UnitId", dimension_id AS "DimensionId", goal_id AS "GoalId", plan_id AS "PlanId",
            metric_id AS "MetricId", actor_id AS "ActorId", created_at AS "CreatedAt", revoked_at AS "RevokedAt"
          FROM hub_management.work_intelligence_links WHERE id = {linkId} AND tenant_id = {tenantId}
            AND organization_id = {account.OrganizationId} AND revoked_at IS NULL
          """).ToListAsync(ct)).SingleOrDefault();
        if (link is null) return NotFound();
        var metrics = await db.Set<MetricSnapshot>().AsNoTracking().Where(x => x.TenantId == tenantId &&
            link.MetricId.HasValue && x.MetricDefinitionId == link.MetricId && x.UnitId == link.UnitId &&
            x.PeriodStart >= start && x.PeriodEnd <= end)
            .OrderBy(x => x.PeriodStart).ThenBy(x => x.Version)
            .Select(x => new { x.Id, x.Value, x.PeriodStart, x.PeriodEnd, x.Version, x.SourceLabel }).ToListAsync(ct);
        var tasks = await db.Set<WorkTask>().AsNoTracking().Where(x => x.OrganizationId == account.OrganizationId &&
            x.ProjectId == link.ProjectId && (!link.TaskId.HasValue || x.Id == link.TaskId))
            .Select(x => new { x.Id, x.Title, x.Status, x.CompletedAt }).ToListAsync(ct);
        var taskIds = tasks.Select(t => t.Id).ToArray();
        var evidence = await db.Set<WorkTaskAttachment>().Where(x => x.OrganizationId == account.OrganizationId && taskIds.Contains(x.WorkTaskId)).CountAsync(ct);
        return Ok(new { link, start, end, tasks, evidence, metrics,
            limitation = "Conclusão de tarefas e variação de indicadores são observações independentes. Não há atribuição causal ou alteração de maturidade e XP." });
    }
}

public sealed record WorkIntelInput(Guid ProjectId, Guid? TaskId, Guid DiagnosticId, Guid? DimensionId, Guid? GoalId, Guid? PlanId, Guid? MetricId);
public sealed record WorkIntelLink(Guid Id, Guid ProjectId, Guid? TaskId, Guid DiagnosticId, Guid TemplateId, int TemplateVersion,
    Guid? ReviewId, Guid? UnitId, Guid? DimensionId, Guid? GoalId, Guid? PlanId, Guid? MetricId, Guid ActorId,
    DateTimeOffset CreatedAt, DateTimeOffset? RevokedAt);

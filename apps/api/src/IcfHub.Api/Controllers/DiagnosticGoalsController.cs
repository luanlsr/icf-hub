using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/goals")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosticGoalsController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private async Task<Diagnostic?> Visible(Guid tenantId, Guid id, CancellationToken ct)
    {
        var membership = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(x => x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id &&
            (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))), ct);
    }

    private Task<List<DiagnosticGoalDto>> Goals(Guid tenantId, Guid id, CancellationToken ct) =>
        db.Database.SqlQuery<DiagnosticGoalDto>($"""
            SELECT g."Id", g."Title", g."DimensionId", d."Name" AS "DimensionName", g."PeriodStart",
              g."DueOn", g."Status", g."UnitId", l.priority_version AS "PriorityVersion"
            FROM hub_client.diagnostic_goal_links l
            JOIN hub_client.goals g ON g."TenantId" = l.tenant_id AND g."Id" = l.goal_id
            JOIN hub_catalog.dimensions d ON d."Id" = g."DimensionId"
            WHERE l.tenant_id = {tenantId} AND l.diagnostic_id = {id}
            ORDER BY g."CreatedAt" DESC
            """).ToListAsync(ct);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiagnosticGoalDto>>> List(Guid tenantId, Guid diagnosticId, CancellationToken ct)
    {
        if (await Visible(tenantId, diagnosticId, ct) is null) return NotFound();
        return await Goals(tenantId, diagnosticId, ct);
    }

    [HttpPost]
    public async Task<ActionResult<DiagnosticGoalDto>> Create(Guid tenantId, Guid diagnosticId, CreateDiagnosticGoal request, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var diagnostic = await Visible(tenantId, diagnosticId, ct);
        if (diagnostic is null) return NotFound();
        if (diagnostic.Status != "completed") return Conflict(new { message = "Conclua o diagnóstico antes de criar a meta." });
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 160 ||
            request.PeriodStart is null || request.DueOn is null || request.DueOn < request.PeriodStart)
            return ValidationProblem("Informe título, dimensão e período válido.");
        var template = await db.Set<DiagnosticTemplate>().AsNoTracking().SingleAsync(x => x.Id == diagnostic.DiagnosticTemplateId, ct);
        if (!await db.Set<MethodologyDimension>().AnyAsync(x => x.MethodologyVersionId == template.MethodologyVersionId &&
            x.DimensionId == request.DimensionId, ct))
            return ValidationProblem("A dimensão não pertence ao modelo do diagnóstico.");
        if (request.PriorityVersion.HasValue && !await db.Database.SqlQuery<int>($"""
            SELECT version AS "Value" FROM hub_client.diagnostic_priorities
            WHERE tenant_id = {tenantId} AND diagnostic_id = {diagnosticId}
              AND version = {request.PriorityVersion.Value} AND dimension_id = {request.DimensionId}
            """).AnyAsync(ct))
            return Conflict(new { message = "A versão da prioridade não corresponde à dimensão." });
        var goal = new Goal { TenantId = tenantId, UnitId = diagnostic.UnitId, DiagnosticId = diagnosticId,
            DimensionId = request.DimensionId, Title = request.Title.Trim(), PeriodStart = request.PeriodStart.Value,
            DueOn = request.DueOn.Value, ResponsibleUserId = user.UserId, Status = "active" };
        db.Add(goal);
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.diagnostic_goal_links (tenant_id, goal_id, diagnostic_id, priority_version, actor_id)
            VALUES ({tenantId}, {goal.Id}, {diagnosticId}, {request.PriorityVersion}, {user.UserId})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "diagnostic.goal_created", "goal", goal.Id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), diagnosticId.ToString(), ct);
        return (await Goals(tenantId, diagnosticId, ct)).Single(x => x.Id == goal.Id);
    }
}

public sealed record CreateDiagnosticGoal(string Title, Guid DimensionId, DateOnly? PeriodStart, DateOnly? DueOn, int? PriorityVersion);
public sealed record DiagnosticGoalDto(Guid Id, string Title, Guid DimensionId, string DimensionName,
    DateOnly PeriodStart, DateOnly? DueOn, string Status, Guid? UnitId, int? PriorityVersion);

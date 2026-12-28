using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SubscriptionsController(AppDbContext db, ICurrentUserContext user, AccessService access, AuditService audit) : ControllerBase
{
    [HttpGet("subscription")]
    public async Task<ActionResult<SubscriptionView>> Get(Guid tenantId, CancellationToken ct)
    {
        var subscription = await db.Set<TenantSubscription>().AsNoTracking().Where(x => x.TenantId == tenantId && x.Status == "active" &&
            x.StartsAt <= DateTimeOffset.UtcNow && (x.EndsAt == null || x.EndsAt > DateTimeOffset.UtcNow))
            .OrderByDescending(x => x.StartsAt).FirstOrDefaultAsync(ct);
        var versions = await Versions(ct);
        var current = subscription is null ? null : versions.SingleOrDefault(x => x.Id == subscription.SubscriptionPlanVersionId);
        var member = await access.RequireMembershipAsync(tenantId, user.UserId, ct);
        return new SubscriptionView(current, versions, AccessPolicy.CanManageTenant(member) ? await Requests(tenantId, ct) : []);
    }

    private async Task<List<PlanVersionDto>> Versions(CancellationToken ct)
    {
        var rows = await (from v in db.Set<SubscriptionPlanVersion>().AsNoTracking()
            join p in db.Set<SubscriptionPlan>() on v.SubscriptionPlanId equals p.Id
            where v.PublishedAt != null orderby p.Code, v.Version descending
            select new { Version = v, p.Code, p.Name }).ToListAsync(ct);
        return rows.Select(x => new PlanVersionDto(x.Version.Id, x.Code, x.Name, x.Version.Version,
            EngagementService.Capabilities(x.Version))).ToList();
    }

    private Task<List<SubscriptionRequestView>> Requests(Guid tenant, CancellationToken ct) =>
        db.Database.SqlQuery<SubscriptionRequestView>($"""
            SELECT r."Id", r."Kind", r."Status", r."RequestedPlanVersionId", r."RequestedByUserId",
              r."CreatedAt", r."ReviewedByUserId", r."ReviewedAt", c.details AS "Details"
            FROM hub_client.subscription_requests r LEFT JOIN hub_client.subscription_request_context c
              ON c.tenant_id = r."TenantId" AND c.request_id = r."Id"
            WHERE r."TenantId" = {tenant} ORDER BY r."CreatedAt" DESC
            """).ToListAsync(ct);

    [HttpPost("subscription/requests")]
    public async Task<IActionResult> RequestPlan(Guid tenantId, CreateSubscriptionRequest input, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId, user.UserId, ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        if (input.Kind is not ("plan" or "service") || string.IsNullOrWhiteSpace(input.Details) || input.Details.Trim().Length > 2000 ||
            (input.Kind == "plan" && !input.PlanVersionId.HasValue) || (input.Kind == "service" && input.PlanVersionId.HasValue))
            return ValidationProblem("Informe tipo, contexto e plano quando aplicável.");
        if (input.PlanVersionId.HasValue && !await db.Set<SubscriptionPlanVersion>().AnyAsync(x =>
            x.Id == input.PlanVersionId && x.PublishedAt != null, ct)) return ValidationProblem("Plano indisponível.");
        var key = $"subscription:{tenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        if (await db.Set<SubscriptionRequest>().AnyAsync(x => x.TenantId == tenantId && x.Status == "requested" &&
            x.Kind == input.Kind && x.RequestedPlanVersionId == input.PlanVersionId, ct))
            return Conflict(new { message = "Já existe uma solicitação pendente equivalente." });
        var current = await db.Set<TenantSubscription>().Where(x => x.TenantId == tenantId && x.Status == "active")
            .OrderByDescending(x => x.StartsAt).FirstOrDefaultAsync(ct);
        if (input.Kind == "plan" && current?.SubscriptionPlanVersionId == input.PlanVersionId)
            return Conflict(new { message = "Este plano já está ativo." });
        var request = new SubscriptionRequest { TenantId = tenantId, TenantSubscriptionId = current?.Id,
            RequestedPlanVersionId = input.PlanVersionId, RequestedByUserId = user.UserId, Kind = input.Kind, Status = "requested" };
        db.Add(request);
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.subscription_request_context (tenant_id, request_id, details)
            VALUES ({tenantId}, {request.Id}, {input.Details.Trim()})
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "subscription.requested", "subscription_request", request.Id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), input.Kind, ct);
        return NoContent();
    }

    [HttpGet("management/subscription/requests"), ManagementAccess]
    public async Task<ActionResult<List<SubscriptionRequestView>>> ReviewList(Guid tenantId, CancellationToken ct)
    {
        if (!await CanReview(tenantId, ct)) return StatusCode(403);
        return await Requests(tenantId, ct);
    }

    private async Task<bool> CanReview(Guid tenant, CancellationToken ct) =>
        await EngagementService.CatalogAdmin(db, ct) && await PortfolioScope.Resolve(db, tenant, ct) is not null;

    [HttpPost("management/subscription/requests/{id:guid}"), ManagementAccess]
    public async Task<IActionResult> Review(Guid tenantId, Guid id, ReviewSubscription input, CancellationToken ct)
    {
        if (!await CanReview(tenantId, ct)) return StatusCode(403);
        if (input.Status is not ("approved" or "rejected")) return ValidationProblem("Decisão inválida.");
        var key = $"subscription:{tenantId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var request = await db.Set<SubscriptionRequest>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);
        if (request is null) return NotFound();
        if (request.Status != "requested") return Conflict(new { message = "Pedido já revisado." });
        var now = DateTimeOffset.UtcNow;
        if (input.Status == "approved" && request.Kind == "plan")
        {
            if (!request.RequestedPlanVersionId.HasValue || !await db.Set<SubscriptionPlanVersion>()
                .AnyAsync(x => x.Id == request.RequestedPlanVersionId && x.PublishedAt != null, ct)) return Conflict();
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_client.tenant_subscriptions SET "Status" = 'ended', "EndsAt" = {now}
                WHERE "TenantId" = {tenantId} AND "Status" = 'active'
                """, ct);
            db.Add(new TenantSubscription { TenantId = tenantId, SubscriptionPlanVersionId = request.RequestedPlanVersionId.Value,
                Status = "active", StartsAt = now });
            await db.SaveChangesAsync(ct);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.subscription_requests SET "Status" = {input.Status}, "ReviewedByUserId" = {user.UserId}, "ReviewedAt" = {now}
            WHERE "TenantId" = {tenantId} AND "Id" = {id}
            """, ct);
        await audit.RecordAsync(tenantId, user.UserId, "subscription.reviewed", "subscription_request", id.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), input.Status, ct);
        return NoContent();
    }

    [HttpGet("gamification")]
    public async Task<ActionResult<GamificationView>> Gamification(Guid tenantId, CancellationToken ct)
    {
        if (!await EngagementService.FeatureAllowed(db, tenantId, "gamification", ct)) return StatusCode(403);
        var events = await db.Set<XpEvent>().AsNoTracking().Where(x => x.TenantId == tenantId && x.UserId == user.UserId)
            .OrderByDescending(x => x.CreatedAt).Select(x => new XpEntry(x.Id, x.Points, x.MissionAssignmentId, x.CreatedAt)).ToListAsync(ct);
        var missions = await (from a in db.Set<MissionAssignment>().AsNoTracking()
            join m in db.Set<Mission>() on new { a.TenantId, Id = a.MissionId } equals new { m.TenantId, m.Id }
            where a.TenantId == tenantId && a.AssigneeUserId == user.UserId
            select new MissionView(a.Id, m.Name, m.ActionItemId, a.Status)).ToListAsync(ct);
        var achievements = await (from a in db.Set<UserAchievement>().AsNoTracking()
            join c in db.Set<Achievement>() on a.AchievementId equals c.Id
            where a.TenantId == tenantId && a.UserId == user.UserId select c.Name).ToListAsync(ct);
        return new GamificationView(events.Sum(x => (long)x.Points), events, missions, achievements);
    }
}

public sealed record CreateSubscriptionRequest(string Kind, Guid? PlanVersionId, string Details);
public sealed record ReviewSubscription(string Status);
public sealed record SubscriptionRequestView(Guid Id, string Kind, string Status, Guid? RequestedPlanVersionId,
    Guid RequestedByUserId, DateTimeOffset CreatedAt, Guid? ReviewedByUserId, DateTimeOffset? ReviewedAt, string? Details);
public sealed record SubscriptionView(PlanVersionDto? Current, IReadOnlyList<PlanVersionDto> Available, IReadOnlyList<SubscriptionRequestView> Requests);
public sealed record XpEntry(Guid Id, int Points, Guid? MissionAssignmentId, DateTimeOffset CreatedAt);
public sealed record MissionView(Guid Id, string Name, Guid? ActionItemId, string Status);
public sealed record GamificationView(long TotalXp, IReadOnlyList<XpEntry> Events, IReadOnlyList<MissionView> Missions, IReadOnlyList<string> Achievements);

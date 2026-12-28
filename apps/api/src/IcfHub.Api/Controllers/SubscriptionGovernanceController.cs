using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/management/catalog")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SubscriptionGovernanceController(AppDbContext db, ICurrentUserContext user) : ControllerBase
{
    public static readonly HashSet<string> Features = ["gamification", "diagnostics", "action_plans", "metric_imports", "consultative_support", "ai_coach"];

    private Task<int> Record(string kind, Guid id, CancellationToken ct) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_management.catalog_publications (id, actor_id, kind, resource_id)
            VALUES ({Guid.NewGuid()}, {user.UserId}, {kind}, {id})
            """, ct);

    [HttpGet]
    public async Task<ActionResult<CatalogHistory>> History(CancellationToken ct)
    {
        if (!await EngagementService.CatalogAdmin(db, ct)) return StatusCode(403);
        var plans = await (from v in db.Set<SubscriptionPlanVersion>().AsNoTracking()
            join p in db.Set<SubscriptionPlan>() on v.SubscriptionPlanId equals p.Id
            orderby p.Code, v.Version descending select new { Version = v, p.Code, p.Name }).ToListAsync(ct);
        var rules = await db.Set<XpRuleVersion>().AsNoTracking().OrderByDescending(x => x.Version)
            .Select(x => new RuleHistory(x.Id, x.Version, x.Points, x.Status)).ToListAsync(ct);
        var achievements = await db.Set<Achievement>().AsNoTracking().Select(x => new AchievementView(x.Id, x.Name)).ToListAsync(ct);
        var publications = await db.Database.SqlQuery<Publication>($"""
            SELECT id AS "Id", actor_id AS "ActorId", kind AS "Kind", resource_id AS "ResourceId",
              created_at AS "CreatedAt" FROM hub_management.catalog_publications ORDER BY created_at DESC LIMIT 100
            """).ToListAsync(ct);
        return new CatalogHistory(plans.Select(x => new PlanVersionDto(x.Version.Id, x.Code, x.Name, x.Version.Version,
            EngagementService.Capabilities(x.Version))).ToList(), rules, achievements, publications);
    }

    [HttpPost("plans")]
    public async Task<ActionResult<PlanVersionDto>> PublishPlan(PublishPlan input, CancellationToken ct)
    {
        if (!await EngagementService.CatalogAdmin(db, ct)) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(input.Code) || input.Code.Trim().Length > 80 ||
            string.IsNullOrWhiteSpace(input.Name) || input.Name.Trim().Length > 160 ||
            input.Features is null || input.Features.Count == 0 || input.Features.Any(x => !Features.Contains(x.Key) ||
                x.Value is null || x.Value.Limit < 0 || (!x.Value.Enabled && x.Value.Limit.HasValue) ||
                (x.Key is "gamification" or "ai_coach" && x.Value.Limit.HasValue)))
            return ValidationProblem("Informe código, nome e recursos válidos. Gamificação não aceita limite.");
        var code = input.Code.Trim();
        var key = $"plan-catalog:{code}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var plan = await db.Set<SubscriptionPlan>().SingleOrDefaultAsync(x => x.Code == code, ct);
        if (plan is not null && plan.Name != input.Name.Trim()) return Conflict(new { message = "O nome do plano existente é imutável." });
        if (plan is null) { plan = new SubscriptionPlan { Code = code, Name = input.Name.Trim() }; db.Add(plan); }
        var version = (await db.Set<SubscriptionPlanVersion>().Where(x => x.SubscriptionPlanId == plan.Id)
            .Select(x => (int?)x.Version).MaxAsync(ct) ?? 0) + 1;
        var published = new SubscriptionPlanVersion { SubscriptionPlanId = plan.Id, Version = version,
            Capabilities = JsonSerializer.Serialize(input.Features, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
            PublishedAt = DateTimeOffset.UtcNow };
        db.Add(published);
        await db.SaveChangesAsync(ct);
        await Record("plan", published.Id, ct);
        return new PlanVersionDto(published.Id, plan.Code, plan.Name, version, input.Features);
    }

    [HttpPost("achievements")]
    public async Task<ActionResult<Guid>> Achievement(PublishAchievement input, CancellationToken ct)
    {
        if (!await EngagementService.CatalogAdmin(db, ct)) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(input.Code) || input.Code.Trim().Length > 80 ||
            string.IsNullOrWhiteSpace(input.Name) || input.Name.Trim().Length > 160) return ValidationProblem("Informe código e nome.");
        if (await db.Set<Achievement>().AnyAsync(x => x.Code == input.Code.Trim(), ct)) return Conflict();
        var achievement = new Achievement { Code = input.Code.Trim(), Name = input.Name.Trim() };
        db.Add(achievement);
        await db.SaveChangesAsync(ct);
        await Record("achievement", achievement.Id, ct);
        return achievement.Id;
    }

    [HttpPost("xp-rules")]
    public async Task<ActionResult<Guid>> PublishRule(PublishXpRule input, CancellationToken ct)
    {
        if (!await EngagementService.CatalogAdmin(db, ct)) return StatusCode(403);
        if (input.Points <= 0 || (input.MonthlyLimit is <= 0) || (input.MonthlyLimit.HasValue == input.Unlimited) ||
            (input.AchievementId.HasValue && !await db.Set<Achievement>().AnyAsync(x => x.Id == input.AchievementId, ct)))
            return ValidationProblem("Informe pontos, limite mensal ou opção ilimitada e uma conquista válida.");
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(74120631)", ct);
        var version = (await db.Set<XpRuleVersion>().Where(x => x.Code == "action_completed").Select(x => (int?)x.Version).MaxAsync(ct) ?? 0) + 1;
        var rule = new XpRuleVersion { Code = "action_completed", Version = version, Status = "published",
            Points = input.Points, PublishedAt = DateTimeOffset.UtcNow,
            Criteria = JsonSerializer.Serialize(new { trigger = "action_completed", achievementId = input.AchievementId,
                monthlyLimit = input.MonthlyLimit, unlimited = input.Unlimited }) };
        db.Add(rule);
        await db.SaveChangesAsync(ct);
        await Record("xp_rule", rule.Id, ct);
        return rule.Id;
    }
}

public sealed record PublishPlan(string Code, string Name, Dictionary<string, PlanEntitlement> Features);
public sealed record PlanVersionDto(Guid Id, string Code, string Name, int Version, Dictionary<string, PlanEntitlement> Features);
public sealed record PublishAchievement(string Code, string Name);
public sealed record PublishXpRule(int Points, Guid? AchievementId, int? MonthlyLimit = null, bool Unlimited = false);
public sealed record RuleHistory(Guid Id, int Version, int? Points, string Status);
public sealed record AchievementView(Guid Id, string Name);
public sealed record Publication(Guid Id, Guid ActorId, string Kind, Guid ResourceId, DateTimeOffset CreatedAt);
public sealed record CatalogHistory(IReadOnlyList<PlanVersionDto> Plans, IReadOnlyList<RuleHistory> Rules,
    IReadOnlyList<AchievementView> Achievements, IReadOnlyList<Publication> Publications);

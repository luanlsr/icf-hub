using System.Text.Json;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public static class EngagementService
{
    public static async Task Award(AppDbContext db, Guid tenant, ActionItem item, CancellationToken ct)
    {
        if (item.AssigneeUserId is not Guid recipient || !await FeatureAllowed(db, tenant, "gamification", ct)) return;
        var awardLock = $"engagement:{tenant}:{recipient}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({awardLock}, 0))", ct);
        var rule = await db.Set<XpRuleVersion>().AsNoTracking().Where(x => x.Code == "action_completed" && x.Status == "published")
            .OrderByDescending(x => x.Version).FirstOrDefaultAsync(ct);
        if (rule?.Points is not int points || points <= 0) return;
        if(rule.Criteria is null) return;
        using(var limits=JsonDocument.Parse(rule.Criteria))
        {
            var root=limits.RootElement;
            if(!root.TryGetProperty("unlimited",out var unlimited) || unlimited.ValueKind!=JsonValueKind.True)
            {
                if(!root.TryGetProperty("monthlyLimit",out var limit) || limit.ValueKind!=JsonValueKind.Number || !limit.TryGetInt32(out var cap) || cap<=0) return;
                var now=DateTimeOffset.UtcNow;
                var start=new DateTimeOffset(now.Year,now.Month,1,0,0,0,TimeSpan.Zero);
                var earned=await db.Set<XpEvent>().Where(x=>x.TenantId==tenant && x.UserId==recipient && x.CreatedAt>=start)
                    .SumAsync(x=>(long?)x.Points,ct) ?? 0;
                if(earned+points>cap) return;
            }
        }
        var key = $"action_completed:{item.Id}";
        if (await db.Set<XpEvent>().AnyAsync(x => x.TenantId == tenant && x.IdempotencyKey == key, ct)) return;
        var mission = new Mission { TenantId = tenant, ActionItemId = item.Id, Name = item.Title,
            Description = "Conclusão de ação com evidência.", Criterion = "{\"trigger\":\"action_completed\"}" };
        var assignment = new MissionAssignment { TenantId = tenant, MissionId = mission.Id, AssigneeUserId = recipient, Status = "completed" };
        db.Add(mission);
        db.Add(assignment);
        db.Add(new MissionProgress { TenantId = tenant, MissionAssignmentId = assignment.Id, SubmittedByUserId = recipient,
            Status = "completed", Notes = $"Ação {item.Id}" });
        db.Add(new XpEvent { TenantId = tenant, XpRuleVersionId = rule.Id, MissionAssignmentId = assignment.Id,
            UserId = recipient, Points = points, IdempotencyKey = key });
        if (rule.Criteria is not null)
        {
            using var json = JsonDocument.Parse(rule.Criteria);
            if (json.RootElement.TryGetProperty("achievementId", out var id) && id.ValueKind == JsonValueKind.String &&
                Guid.TryParse(id.GetString(), out var achievement) &&
                !await db.Set<UserAchievement>().AnyAsync(x => x.TenantId == tenant && x.UserId == recipient && x.AchievementId == achievement, ct))
                db.Add(new UserAchievement { TenantId = tenant, UserId = recipient, AchievementId = achievement, AwardedAt = DateTimeOffset.UtcNow });
        }
        await db.SaveChangesAsync(ct);
    }

    public static async Task<bool> CatalogAdmin(AppDbContext db, CancellationToken ct) =>
        (await db.Database.SqlQuery<bool>($"SELECT hub_management.catalog_admin() AS \"Value\"").ToListAsync(ct)).Single();

    public static async Task<bool> FeatureAllowed(AppDbContext db, Guid tenant, string feature, CancellationToken ct, bool requireContract = false)
    {
        var subscription = await db.Set<TenantSubscription>().AsNoTracking().Where(x => x.TenantId == tenant && x.Status == "active" &&
            x.StartsAt <= DateTimeOffset.UtcNow && (x.EndsAt == null || x.EndsAt > DateTimeOffset.UtcNow))
            .OrderByDescending(x => x.StartsAt).FirstOrDefaultAsync(ct);
        // Existing workspaces remain available until a contract is explicitly activated.
        if (subscription is null) return !requireContract;
        var version = await db.Set<SubscriptionPlanVersion>().AsNoTracking().SingleAsync(x => x.Id == subscription.SubscriptionPlanVersionId, ct);
        return Capabilities(version).TryGetValue(feature, out var entitlement) && entitlement.Enabled;
    }

    public static async Task<bool> CanCreate(AppDbContext db, Guid tenant, string feature, CancellationToken ct)
    {
        var key = $"entitlement:{tenant}:{feature}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        var subscription = await db.Set<TenantSubscription>().AsNoTracking().Where(x => x.TenantId == tenant && x.Status == "active" &&
            x.StartsAt <= DateTimeOffset.UtcNow && (x.EndsAt == null || x.EndsAt > DateTimeOffset.UtcNow))
            .OrderByDescending(x => x.StartsAt).FirstOrDefaultAsync(ct);
        if (subscription is null) return true;
        var version = await db.Set<SubscriptionPlanVersion>().AsNoTracking().SingleAsync(x => x.Id == subscription.SubscriptionPlanVersionId, ct);
        if (!Capabilities(version).TryGetValue(feature, out var entitlement) || !entitlement.Enabled) return false;
        if (!entitlement.Limit.HasValue) return true;
        var count = feature switch {
            "diagnostics" => await db.Set<Diagnostic>().CountAsync(x => x.TenantId == tenant, ct),
            "action_plans" => await db.Set<ActionPlan>().CountAsync(x => x.TenantId == tenant && x.Status == "active", ct),
            "metric_imports" => await db.Set<DataImportBatch>().CountAsync(x => x.TenantId == tenant, ct),
            "consultative_support" => await db.Set<SupportRequest>().CountAsync(x => x.TenantId == tenant, ct),
            _ => int.MaxValue
        };
        return count < entitlement.Limit.Value;
    }

    public static Dictionary<string, PlanEntitlement> Capabilities(SubscriptionPlanVersion version) =>
        version.Capabilities is null ? [] : JsonSerializer.Deserialize<Dictionary<string, PlanEntitlement>>(version.Capabilities,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
}

public sealed record PlanEntitlement(bool Enabled, int? Limit);

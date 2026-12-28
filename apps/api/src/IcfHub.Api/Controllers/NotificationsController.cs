using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/notifications")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class NotificationsController(AppDbContext db, ICurrentUserContext user) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InboxItem>>> List(Guid tenantId, CancellationToken ct)
    {
        return await db.Database.SqlQuery<InboxItem>($"""
            SELECT n."Id", n."Title", n."Body", n."ReadAt", n."CreatedAt", d."Status",
              d."Attempts", d."Failure", l.diagnostic_id AS "DiagnosticId", l.action_id AS "ActionId"
            FROM hub_client.notifications n
            JOIN hub_client.notification_deliveries d ON d."TenantId" = n."TenantId" AND d."NotificationId" = n."Id"
            JOIN hub_client.notification_action_links l ON l.tenant_id = n."TenantId" AND l.notification_id = n."Id"
            WHERE n."TenantId" = {tenantId} AND n."RecipientUserId" = {user.UserId}
            ORDER BY n."CreatedAt" DESC LIMIT 100
            """).ToListAsync(ct);
    }

    [HttpPost("{id:guid}/deliver")]
    public async Task<IActionResult> Deliver(Guid tenantId, Guid id, CancellationToken ct)
    {
        // Internal delivery is the inbox itself. Retrying a delivered item is idempotent.
        var changed = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.notification_deliveries d
            SET "Status" = CASE WHEN d."Channel" = 'in_app' THEN 'delivered' ELSE 'failed' END,
                "Attempts" = d."Attempts" + 1,
                "DeliveredAt" = CASE WHEN d."Channel" = 'in_app' THEN now() ELSE NULL END,
                "Failure" = CASE WHEN d."Channel" = 'in_app' THEN NULL ELSE 'Canal indisponível' END
            FROM hub_client.notifications n
            WHERE d."TenantId" = {tenantId} AND d."NotificationId" = {id}
              AND n."TenantId" = d."TenantId" AND n."Id" = d."NotificationId"
              AND n."RecipientUserId" = {user.UserId} AND d."Status" IN ('pending', 'failed')
            """, ct);
        if (changed > 0 || await db.Set<Notification>().AnyAsync(n => n.TenantId == tenantId && n.Id == id && n.RecipientUserId == user.UserId, ct))
            return NoContent();
        return NotFound();
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> Read(Guid tenantId, Guid id, CancellationToken ct)
    {
        var changed = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.notifications n SET "ReadAt" = COALESCE(n."ReadAt", now())
            WHERE n."TenantId" = {tenantId} AND n."Id" = {id} AND n."RecipientUserId" = {user.UserId}
              AND EXISTS (SELECT 1 FROM hub_client.notification_deliveries d WHERE d."TenantId" = n."TenantId"
                AND d."NotificationId" = n."Id" AND d."Status" = 'delivered')
            """, ct);
        return changed == 0 ? NotFound() : NoContent();
    }
}

public sealed record InboxItem(Guid Id, string Title, string Body, DateTimeOffset? ReadAt, DateTimeOffset CreatedAt,
    string Status, int Attempts, string? Failure, Guid DiagnosticId, Guid? ActionId);

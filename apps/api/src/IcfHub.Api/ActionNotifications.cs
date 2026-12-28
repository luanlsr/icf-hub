using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public static class ActionNotifications
{
    public static async Task Enqueue(AppDbContext db, Guid tenant, Guid recipient, Guid diagnostic, Guid action, CancellationToken ct)
    {
        var notification = new Notification { TenantId = tenant, RecipientUserId = recipient,
            Title = "Atualização de ação", Body = "Uma ação do plano foi atualizada. Consulte a execução." };
        db.Add(notification);
        db.Add(new NotificationDelivery { TenantId = tenant, NotificationId = notification.Id, Channel = "in_app", Status = "pending" });
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.notification_action_links (tenant_id, notification_id, diagnostic_id, action_id)
            VALUES ({tenant}, {notification.Id}, {diagnostic}, {action})
            """, ct);
    }
}

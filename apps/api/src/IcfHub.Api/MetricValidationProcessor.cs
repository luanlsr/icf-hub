using System.Text;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public sealed record MetricImportPayload(string Format, byte[]? Content);

public sealed class MetricValidationProcessor(AppDbContext db, AccessService access, MetricFileValidator validator, AuditService audit)
{
    public async Task ProcessAsync(Guid tenantId, Guid batchId, Guid actorId, Guid jobId, CancellationToken cancellationToken)
    {
        await access.RequireTenantManagerAsync(tenantId, actorId, cancellationToken);
        var payload = (await db.Database.SqlQuery<MetricImportPayload>($"""
            SELECT format AS "Format", content AS "Content" FROM hub_client.metric_import_payloads
            WHERE tenant_id = {tenantId} AND batch_id = {batchId}
            """).ToListAsync(cancellationToken)).SingleOrDefault();
        if (payload?.Content is null) throw new MetricValidationException("Conteúdo indisponível.");
        var content = payload.Format == "xlsx" ? MetricWorkbook.ReadCsv(payload.Content)
            : new UTF8Encoding(false, true).GetString(payload.Content);
        if (Encoding.UTF8.GetByteCount(content) > 1_048_576) throw new MetricValidationException("Conteúdo expandido excede o limite.");
        var rows = await validator.ValidateAsync(tenantId, content, cancellationToken);
        foreach (var row in rows)
            db.Add(new DataImportRow { TenantId = tenantId, DataImportBatchId = batchId, RowNumber = row.Number,
                Status = row.Status, NormalizedData = row.Data, Errors = row.Errors });
        await db.SaveChangesAsync(cancellationToken);
        var status = rows.Any(row => row.Status == "rejected") ? "partial" : "ready";
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.data_import_batches SET "Status" = {status} WHERE "TenantId" = {tenantId} AND "Id" = {batchId}
            """, cancellationToken);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE hub_client.metric_import_payloads SET content = NULL WHERE tenant_id = {tenantId} AND batch_id = {batchId}
            """, cancellationToken);
        await audit.RecordAsync(tenantId, actorId, "metric_import.staged", "data_import", batchId.ToString(),
            new AuditRequestContext(null, null, jobId.ToString()), null, cancellationToken);
    }
}

using System.Text.Json;
using IcfHub.Application;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api;

public sealed class MetricImportConflictException(int rowNumber) : Exception("Uma linha possui valor diferente do registro atual.")
{
    public int RowNumber { get; } = rowNumber;
}

public sealed class MetricImportProcessor(AppDbContext db, AccessService access, AuditService audit)
{
    public async Task ProcessAsync(Guid tenantId, Guid batchId, Guid actorId, Guid jobId, CancellationToken cancellationToken)
    {
        // Permissions may have changed since the request was queued.
        await access.RequireTenantManagerAsync(tenantId, actorId, cancellationToken);
        if (await db.AuditEntries.AnyAsync(item => item.TenantId == tenantId && item.Action == "metric_import.confirmed"
            && item.ResourceId == batchId.ToString(), cancellationToken)) return;
        var rows = await db.Set<DataImportRow>().AsNoTracking().Where(item => item.TenantId == tenantId && item.DataImportBatchId == batchId && item.Status == "valid")
            .ToListAsync(cancellationToken);
        if (rows.Count == 0) throw new InvalidOperationException("Não há linhas válidas para confirmar.");
        var inputs = rows.Select(row => (Row: row, Input: JsonSerializer.Deserialize<ImportedMetric>(row.NormalizedData!,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!))
            .OrderBy(item => MetricIdentity.Code(item.Input.Name, item.Input.Dimension, item.Input.MeasureUnit)).ToList();
        var inserted = 0;
        var skipped = 0;
        foreach (var (row, input) in inputs)
        {
            var code = MetricIdentity.Code(input.Name, input.Dimension, input.MeasureUnit);
            var metricLock = $"metric:{tenantId}:{code}";
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({metricLock}, 0))", cancellationToken);
            var definition = await db.Set<MetricDefinition>().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Code == code, cancellationToken);
            MetricSnapshot? latest = null;
            if (definition is not null)
                latest = await db.Set<MetricSnapshot>().Where(item => item.TenantId == tenantId && item.MetricDefinitionId == definition.Id
                    && item.UnitId == input.UnitId && item.PeriodStart == input.PeriodStart && item.PeriodEnd == input.PeriodEnd)
                    .OrderByDescending(item => item.Version).FirstOrDefaultAsync(cancellationToken);
            if (latest is not null)
            {
                if (latest.Value != input.Value) throw new MetricImportConflictException(row.RowNumber);
                skipped++;
                continue;
            }
            if (definition is null)
            {
                definition = new MetricDefinition { TenantId = tenantId, Code = code, Name = input.Name, DeclaredDimension = input.Dimension, Unit = input.MeasureUnit };
                db.Add(definition);
            }
            db.Add(new MetricSnapshot { TenantId = tenantId, MetricDefinitionId = definition.Id, UnitId = input.UnitId,
                Value = input.Value, PeriodStart = input.PeriodStart, PeriodEnd = input.PeriodEnd, Version = 1,
                DataImportRowId = row.Id, EnteredByUserId = actorId, SourceLabel = input.Source });
            await db.SaveChangesAsync(cancellationToken);
            inserted++;
        }
        await audit.RecordAsync(tenantId, actorId, "metric_import.confirmed", "data_import", batchId.ToString(),
            new AuditRequestContext(null, null, jobId.ToString()), JsonSerializer.Serialize(new { inserted, skipped }), cancellationToken);
    }
}

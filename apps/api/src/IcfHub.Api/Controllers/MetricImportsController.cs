using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace IcfHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tenants/{tenantId:guid}/metric-imports")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class MetricImportsController(AppDbContext db, AccessService access, ICurrentUserContext currentUser, AuditService audit) : ControllerBase
{
    private const int MaxBytes = 1_048_576;

    [HttpPost]
    [RequestSizeLimit(1_100_000)]
    public Task<ActionResult<ImportPreview>> Stage(Guid tenantId, StageMetricImport request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Content)) return Task.FromResult<ActionResult<ImportPreview>>(ValidationProblem("Informe o conteúdo CSV."));
        return StageCore(tenantId, request.FileName, Encoding.UTF8.GetBytes(request.Content), "csv", request.PreviousBatchId, cancellationToken);
    }

    [HttpPost("excel")]
    [RequestSizeLimit(1_500_000)]
    public async Task<ActionResult<ImportPreview>> StageExcel(Guid tenantId, StageMetricWorkbook request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.ContentBase64) || request.ContentBase64.Length > 1_398_104)
            return ValidationProblem("Informe um arquivo XLSX de até 1 MB.");
        try
        {
            return await StageCore(tenantId, request.FileName, Convert.FromBase64String(request.ContentBase64), "xlsx", request.PreviousBatchId, cancellationToken);
        }
        catch (FormatException) { return ValidationProblem("O conteúdo XLSX é inválido."); }
    }

    private async Task<ActionResult<ImportPreview>> StageCore(Guid tenantId, string fileName, byte[] bytes, string format, Guid? previousBatchId, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 160 || !fileName.EndsWith("." + format, StringComparison.OrdinalIgnoreCase) || bytes.Length == 0)
            return ValidationProblem("Informe um arquivo válido com nome de até 160 caracteres.");
        if (bytes.Length > MaxBytes) return StatusCode(413);
        var hash = Convert.ToHexString(SHA256.HashData(bytes));
        var lockKey = $"metric-import:{tenantId}:{hash}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))", cancellationToken);
        var existing = await db.Set<DataImportBatch>().FromSqlInterpolated($"""
            SELECT * FROM hub_client.data_import_batches WHERE "TenantId" = {tenantId} AND "Mapping" ->> 'Sha256' = {hash}
            """).AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        if (existing is not null) return await Preview(tenantId, existing, cancellationToken);
        if (!await EngagementService.CanCreate(db, tenantId, "metric_imports", cancellationToken))
            return StatusCode(403, new { message = "Recurso indisponível ou limite do plano atingido." });

        var version = 1;
        if (previousBatchId.HasValue)
        {
            var previous = await db.Set<DataImportBatch>().AsNoTracking()
                .SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == previousBatchId, cancellationToken);
            if (previous is null) return NotFound();
            var metadata = JsonSerializer.Deserialize<ImportMetadata>(previous.Mapping!);
            version = (metadata?.Version ?? 0) + 1;
        }
        var batch = new DataImportBatch { TenantId = tenantId, RequestedByUserId = currentUser.UserId,
            Status = "validating", Mapping = JsonSerializer.Serialize(new ImportMetadata(fileName.Trim(), hash, version, previousBatchId)) };
        db.Add(batch);
        await db.SaveChangesAsync(cancellationToken);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO hub_client.metric_import_payloads (tenant_id, batch_id, format, content)
            VALUES ({tenantId}, {batch.Id}, {format}, {bytes})
            """, cancellationToken);
        await MetricImportQueue.EnqueueAsync(db, tenantId, batch.Id, currentUser.UserId, cancellationToken, "validate");
        await audit.RecordAsync(tenantId, currentUser.UserId, "metric_import.queued", "data_import", batch.Id.ToString(),
            new AuditRequestContext(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier),
            null, cancellationToken);
        return await Preview(tenantId, batch, cancellationToken);
    }
    [HttpGet("{batchId:guid}")]
    public async Task<ActionResult<ImportPreview>> Get(Guid tenantId, Guid batchId, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var batch = await db.Set<DataImportBatch>().AsNoTracking().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == batchId, cancellationToken);
        return batch is null ? NotFound() : await Preview(tenantId, batch, cancellationToken);
    }

    [HttpPost("{batchId:guid}/confirm")]
    public async Task<ActionResult<ImportPreview>> Confirm(Guid tenantId, Guid batchId, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var lockKey = $"metric-import-confirm:{tenantId}:{batchId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))", cancellationToken);
        var batch = await db.Set<DataImportBatch>().AsNoTracking().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == batchId, cancellationToken);
        if (batch is null) return NotFound();
        if (await IsConfirmed(tenantId, batchId, cancellationToken)) return await Preview(tenantId, batch, cancellationToken);
        if (batch.Status is not ("ready" or "partial")) return Conflict(new { message = "A validação ainda não foi concluída." });
        if (!await db.Set<DataImportRow>().AnyAsync(item => item.TenantId == tenantId && item.DataImportBatchId == batchId && item.Status == "valid", cancellationToken))
            return ValidationProblem("Não há linhas válidas para confirmar.");
        await MetricImportQueue.EnqueueAsync(db, tenantId, batchId, currentUser.UserId, cancellationToken);
        return await Preview(tenantId, batch, cancellationToken);
    }

    [HttpPost("{batchId:guid}/retry-validation")]
    public async Task<ActionResult<ImportPreview>> RetryValidation(Guid tenantId, Guid batchId, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var lockKey = $"metric-import:{tenantId}:{batchId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))", cancellationToken);
        var batch = await db.Set<DataImportBatch>().AsNoTracking()
            .SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Id == batchId, cancellationToken);
        if (batch is null) return NotFound();
        var job = await MetricImportQueue.StateAsync(db, tenantId, batchId, cancellationToken);
        if (batch.Status != "validating" || job?.Status != "failed" || job.Failure == "invalid_file")
            return Conflict(new { message = "Envie um arquivo corrigido ou consulte o estado atual." });
        var available = await db.Database.SqlQuery<bool>($"""
            SELECT content IS NOT NULL AS "Value" FROM hub_client.metric_import_payloads
            WHERE tenant_id = {tenantId} AND batch_id = {batchId}
            """).ToListAsync(cancellationToken);
        if (!available.Contains(true)) return Conflict(new { message = "Conteúdo indisponível. Envie o arquivo novamente." });
        await MetricImportQueue.EnqueueAsync(db, tenantId, batchId, currentUser.UserId, cancellationToken, "validate");
        await audit.RecordAsync(tenantId, currentUser.UserId, "metric_import.validation_retried", "data_import", batchId.ToString(),
            new AuditRequestContext(null, null, HttpContext.TraceIdentifier), null, cancellationToken);
        return await Preview(tenantId, batch, cancellationToken);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ImportSummary>>> List(Guid tenantId, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var batches = await db.Set<DataImportBatch>().FromSqlInterpolated($"""
            SELECT * FROM hub_client.data_import_batches WHERE "TenantId" = {tenantId} AND "Mapping" ? 'Sha256'
            """).AsNoTracking().OrderByDescending(item => item.CreatedAt).Take(50).ToListAsync(cancellationToken);
        var ids = batches.Select(batch => batch.Id.ToString()).ToArray();
        var jobs = await MetricImportQueue.StatusesAsync(db, tenantId, batches.Select(batch => batch.Id).ToArray(), cancellationToken);
        var confirmed = await db.AuditEntries.AsNoTracking().Where(item => item.TenantId == tenantId && item.Action == "metric_import.confirmed"
            && item.ResourceId != null && ids.Contains(item.ResourceId)).Select(item => item.ResourceId).ToListAsync(cancellationToken);
        return batches.Select(batch =>
        {
            var metadata = JsonSerializer.Deserialize<ImportMetadata>(batch.Mapping!)!;
            return new ImportSummary(batch.Id, metadata.FileName, metadata.Version,
                confirmed.Contains(batch.Id.ToString()) ? "confirmed" : (jobs.GetValueOrDefault(batch.Id) is "completed" ? batch.Status : jobs.GetValueOrDefault(batch.Id)) ?? batch.Status, batch.CreatedAt);
        }).ToList();
    }

    private async Task<ImportPreview> Preview(Guid tenantId, DataImportBatch batch, CancellationToken cancellationToken)
    {
        var metadata = JsonSerializer.Deserialize<ImportMetadata>(batch.Mapping!)!;
        var job = await MetricImportQueue.StateAsync(db, tenantId, batch.Id, cancellationToken);
        var batchStatus = batch.Status;
        if (batchStatus == "validating" && job?.Status == "completed")
            batchStatus = await db.Set<DataImportBatch>().Where(item => item.TenantId == tenantId && item.Id == batch.Id)
                .Select(item => item.Status).SingleAsync(cancellationToken);
        var rows = await db.Set<DataImportRow>().AsNoTracking().Where(row => row.TenantId == tenantId && row.DataImportBatchId == batch.Id)
            .OrderBy(row => row.RowNumber).Select(row => new ImportRowPreview(row.RowNumber, row.Status, row.Errors)).ToListAsync(cancellationToken);
        var confirmed = await IsConfirmed(tenantId, batch.Id, cancellationToken);
        return new ImportPreview(batch.Id, metadata.FileName, metadata.Version, metadata.PreviousBatchId,
            confirmed ? "confirmed" : batchStatus == "validating" ? (job?.Status == "failed" ? "failed" : job?.Status ?? "queued") : job?.Status == "completed" ? batchStatus : job?.Status ?? batchStatus, rows, job?.Attempts ?? 0, job?.Failure);
    }

    private Task<bool> IsConfirmed(Guid tenantId, Guid batchId, CancellationToken cancellationToken) =>
        db.AuditEntries.AnyAsync(item => item.TenantId == tenantId && item.Action == "metric_import.confirmed"
            && item.ResourceId == batchId.ToString(), cancellationToken);
}

internal sealed record ImportedMetric(string Name, string Dimension, string MeasureUnit, Guid? UnitId, decimal Value,
    DateOnly PeriodStart, DateOnly PeriodEnd, string Source);

public sealed record StageMetricImport(string FileName, string Content, Guid? PreviousBatchId);
public sealed record StageMetricWorkbook(string FileName, string ContentBase64, Guid? PreviousBatchId);
public sealed record ImportMetadata(string FileName, string Sha256, int Version, Guid? PreviousBatchId);
public sealed record ImportRowPreview(int RowNumber, string Status, string? Errors);
public sealed record ImportPreview(Guid Id, string FileName, int Version, Guid? PreviousBatchId, string Status, IReadOnlyList<ImportRowPreview> Rows, int Attempts = 0, string? Failure = null);
public sealed record ImportSummary(Guid Id, string FileName, int Version, string Status, DateTimeOffset CreatedAt);

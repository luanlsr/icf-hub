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
[Route("api/v1/tenants/{tenantId:guid}/metrics")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class MetricsController(AppDbContext db, AccessService access, AuditService audit, ICurrentUserContext currentUser) : ControllerBase
{
    [HttpGet("{snapshotId:guid}/provenance")]
    public async Task<ActionResult<MetricProvenance>> Provenance(Guid tenantId, Guid snapshotId, CancellationToken cancellationToken)
    {
        var membership = await access.RequireMembershipAsync(tenantId, currentUser.UserId, cancellationToken);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(item => item.UnitId).ToArray();
        var snapshot = await db.Set<MetricSnapshot>().AsNoTracking().SingleOrDefaultAsync(item =>
            item.TenantId == tenantId && item.Id == snapshotId &&
            (global || (item.UnitId.HasValue && units.Contains(item.UnitId.Value))), cancellationToken);
        if (snapshot is null) return NotFound();

        var row = snapshot.DataImportRowId.HasValue
            ? await db.Set<DataImportRow>().AsNoTracking().Where(item => item.TenantId == tenantId && item.Id == snapshot.DataImportRowId)
                .Select(item => new { item.DataImportBatchId, item.RowNumber }).SingleOrDefaultAsync(cancellationToken)
            : null;
        var batch = row is null ? null : await db.Set<DataImportBatch>().AsNoTracking()
            .Where(item => item.TenantId == tenantId && item.Id == row.DataImportBatchId)
            .Select(item => item.Mapping).SingleOrDefaultAsync(cancellationToken);
        ImportMetadata? metadata = null;
        if (batch is not null)
        {
            try { metadata = JsonSerializer.Deserialize<ImportMetadata>(batch); }
            catch (JsonException) { /* Legacy imports may have a different mapping. */ }
        }
        return new MetricProvenance(snapshot.Id, snapshot.SourceLabel, snapshot.EnteredByUserId, snapshot.CreatedAt,
            row?.DataImportBatchId, row?.RowNumber, metadata?.FileName, metadata?.Sha256, metadata?.Version, metadata?.PreviousBatchId);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MetricResponse>>> List(Guid tenantId, CancellationToken cancellationToken)
    {
        var membership = await access.RequireMembershipAsync(tenantId, currentUser.UserId, cancellationToken);
        var global = membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units = membership.UnitScopes.Select(item => item.UnitId).ToArray();
        var rows = await (from snapshot in db.Set<MetricSnapshot>().AsNoTracking()
            join definition in db.Set<MetricDefinition>().AsNoTracking()
                on new { snapshot.TenantId, Id = snapshot.MetricDefinitionId } equals new { definition.TenantId, definition.Id }
            where snapshot.TenantId == tenantId && (global || (snapshot.UnitId.HasValue && units.Contains(snapshot.UnitId.Value)))
            orderby snapshot.CreatedAt descending
            select new MetricResponse(snapshot.Id, definition.Id, definition.Name, definition.DeclaredDimension,
                definition.Unit, snapshot.UnitId, snapshot.Value, snapshot.PeriodStart, snapshot.PeriodEnd,
                snapshot.Version, snapshot.SourceLabel, snapshot.EnteredByUserId, snapshot.CreatedAt,
                db.Set<DataImportRow>().Where(row => row.TenantId == tenantId && row.Id == snapshot.DataImportRowId)
                    .Select(row => (Guid?)row.DataImportBatchId).FirstOrDefault()))
            .ToListAsync(cancellationToken);
        return rows;
    }

    [HttpPost]
    public async Task<ActionResult<MetricResponse>> Create(Guid tenantId, ManualMetricRequest request, CancellationToken cancellationToken)
    {
        try { await access.RequireTenantManagerAsync(tenantId, currentUser.UserId, cancellationToken); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        if (!ValidText(request.Name) || !ValidText(request.Dimension) || !ValidText(request.MeasureUnit) || !ValidText(request.Source))
            return ValidationProblem("Informe indicador, dimensão, unidade de medida e origem com até 160 caracteres.");
        if (request.PeriodStart is null || request.PeriodEnd is null || request.Value is null ||
            request.PeriodEnd < request.PeriodStart || request.ExpectedVersion < 0 ||
            Math.Abs(request.Value.Value) >= 10000000000000000m || decimal.Round(request.Value.Value, 8) != request.Value.Value)
            return ValidationProblem("Informe um período válido, valor com até oito casas decimais e versão válida.");
        if (request.UnitId.HasValue && !await db.BusinessUnits.AnyAsync(item => item.TenantId == tenantId && item.Id == request.UnitId, cancellationToken))
            return ValidationProblem("A filial não pertence à empresa.");

        var name = request.Name.Trim();
        var dimension = request.Dimension.Trim();
        var measure = request.MeasureUnit.Trim();
        var source = request.Source.Trim();
        var code = MetricIdentity.Code(name, dimension, measure);
        var lockKey = $"metric:{tenantId}:{code}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))", cancellationToken);
        var definition = await db.Set<MetricDefinition>().SingleOrDefaultAsync(item => item.TenantId == tenantId && item.Code == code, cancellationToken);
        var version = definition is null ? 0 : await db.Set<MetricSnapshot>()
            .Where(item => item.TenantId == tenantId && item.MetricDefinitionId == definition.Id && item.UnitId == request.UnitId
                && item.PeriodStart == request.PeriodStart && item.PeriodEnd == request.PeriodEnd)
            .MaxAsync(item => (int?)item.Version, cancellationToken) ?? 0;
        if (version != request.ExpectedVersion)
            return Conflict(new { currentVersion = version, message = "O indicador possui outra versão. Atualize a consulta antes de salvar." });
        if (definition is null)
        {
            definition = new MetricDefinition { TenantId = tenantId, Code = code, Name = name, DeclaredDimension = dimension, Unit = measure };
            db.Add(definition);
        }
        var snapshot = new MetricSnapshot { TenantId = tenantId, MetricDefinitionId = definition.Id, UnitId = request.UnitId,
            Value = request.Value.Value, PeriodStart = request.PeriodStart.Value, PeriodEnd = request.PeriodEnd.Value,
            Version = version + 1, EnteredByUserId = currentUser.UserId, SourceLabel = source };
        db.Add(snapshot);
        var context = new AuditRequestContext(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), HttpContext.TraceIdentifier);
        await audit.RecordAsync(tenantId, currentUser.UserId, "metric.version_created", "metric_snapshot", snapshot.Id.ToString(), context, null, cancellationToken);
        return Ok(new MetricResponse(snapshot.Id, definition.Id, definition.Name, definition.DeclaredDimension, definition.Unit,
            snapshot.UnitId, snapshot.Value, snapshot.PeriodStart, snapshot.PeriodEnd, snapshot.Version, snapshot.SourceLabel,
            snapshot.EnteredByUserId, snapshot.CreatedAt));
    }

    private static bool ValidText(string? value) => !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= 160;
}

public sealed record ManualMetricRequest(string Name, string Dimension, string MeasureUnit, Guid? UnitId,
    decimal? Value, DateOnly? PeriodStart, DateOnly? PeriodEnd, string Source, int ExpectedVersion);
public sealed record MetricResponse(Guid Id, Guid DefinitionId, string Name, string? Dimension, string MeasureUnit,
    Guid? UnitId, decimal Value, DateOnly PeriodStart, DateOnly PeriodEnd, int Version, string? Source,
    Guid? EnteredByUserId, DateTimeOffset CreatedAt, Guid? ImportBatchId = null);
public sealed record MetricProvenance(Guid SnapshotId, string? Source, Guid? EnteredByUserId, DateTimeOffset CreatedAt,
    Guid? ImportBatchId, int? RowNumber, string? FileName, string? FileSha256, int? ImportVersion, Guid? PreviousBatchId);

internal static class MetricIdentity
{
    public static string Code(string name, string dimension, string measure)
    {
        var identity = JsonSerializer.Serialize(new[] { name.Trim().ToUpperInvariant(), dimension.Trim().ToUpperInvariant(), measure.Trim().ToUpperInvariant() });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity)));
    }
}

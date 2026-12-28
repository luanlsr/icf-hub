using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/metric-interpretations")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class MetricInterpretationsController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    private static readonly string[] Categories = ["service","first-response","follow-up","loss","objection","seller","margin","discount","stock","mix"];
    [HttpGet("alerts")]
    public async Task<IActionResult> Alerts(Guid tenantId,CancellationToken ct)
    {
        try { await access.RequireMembershipAsync(tenantId,user.UserId,ct); }
        catch(UnauthorizedAccessException) { return StatusCode(403); }
        return Ok(await db.Database.SqlQuery<MetricAlertRule>($"""
          SELECT id AS "Id",interpretation_id AS "InterpretationId",kind AS "Kind",comparison AS "Comparison",
            threshold AS "Threshold",reason AS "Reason",next_step AS "NextStep",approved_by AS "ApprovedBy"
          FROM hub_client.metric_alert_rules WHERE tenant_id={tenantId}
          """).ToListAsync(ct));
    }
    [HttpPost("alerts")]
    public async Task<IActionResult> ApproveAlert(Guid tenantId, AlertInput input,CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId,user.UserId,ct); }
        catch(UnauthorizedAccessException) { return StatusCode(403); }
        if(input.Kind is not ("conversion" or "unanswered-leads" or "target-risk" or "stagnation") ||
           input.Comparison is not ("lt" or "gt" or "eq") || Math.Abs(input.Threshold)>=10000000000000000m ||
           decimal.Round(input.Threshold,8)!=input.Threshold || string.IsNullOrWhiteSpace(input.Reason) ||
           input.Reason.Length>1000 || string.IsNullOrWhiteSpace(input.NextStep) || input.NextStep.Length>1000) return BadRequest();
        if(!await db.Database.SqlQuery<bool>($"""
          SELECT EXISTS(SELECT 1 FROM hub_client.metric_interpretations WHERE tenant_id={tenantId} AND id={input.InterpretationId}
            AND grain IN ('company','unit')) AS "Value"
          """).SingleAsync(ct)) return NotFound();
        var id=Guid.NewGuid();
        var n=await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.metric_alert_rules(id,tenant_id,interpretation_id,kind,comparison,threshold,reason,next_step,approved_by)
          VALUES ({id},{tenantId},{input.InterpretationId},{input.Kind},{input.Comparison},{input.Threshold},{input.Reason.Trim()},{input.NextStep.Trim()},{user.UserId})
          ON CONFLICT(tenant_id,interpretation_id,kind) DO NOTHING
          """,ct);
        if(n==0) return Conflict();
        await audit.RecordAsync(tenantId,user.UserId,"metric.alert_approved","metric_alert",id.ToString(),
          new AuditRequestContext(null,null,HttpContext.TraceIdentifier),input.Kind,ct);
        return Ok(new {id});
    }
    [HttpGet]
    public async Task<IActionResult> List(Guid tenantId, CancellationToken ct)
    {
        try { await access.RequireMembershipAsync(tenantId,user.UserId,ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        var rows=await db.Database.SqlQuery<MetricInterpretation>($"""
          SELECT id AS "Id",definition_id AS "DefinitionId",category AS "Category",grain AS "Grain",
            source AS "Source",description AS "Description",formula_reference AS "FormulaReference",
            version AS "Version",approved_by AS "ApprovedBy",created_at AS "CreatedAt"
          FROM hub_client.metric_interpretations WHERE tenant_id={tenantId} ORDER BY version DESC
          """).ToListAsync(ct);
        return Ok(rows);
    }
    [HttpPost]
    public async Task<IActionResult> Approve(Guid tenantId, InterpretationInput input, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId,user.UserId,ct); }
        catch (UnauthorizedAccessException) { return StatusCode(403); }
        static bool Text(string? s,int max) => !string.IsNullOrWhiteSpace(s) && s.Trim().Length<=max;
        if(!Categories.Contains(input.Category) || input.Grain is not ("company" or "unit" or "seller" or "product") ||
            !Text(input.Source,160) || !Text(input.Description,2000) || input.FormulaReference?.Length>1000) return BadRequest();
        var hasObservation=input.Grain is "seller" or "product"
          ? await db.Database.SqlQuery<bool>($"""
              SELECT EXISTS(SELECT 1 FROM hub_client.commercial_observations WHERE tenant_id={tenantId}
                AND definition_id={input.DefinitionId} AND grain={input.Grain} AND source={input.Source.Trim()}) AS "Value"
              """).SingleAsync(ct)
          : await db.Set<MetricSnapshot>().AnyAsync(x=>x.TenantId==tenantId && x.MetricDefinitionId==input.DefinitionId &&
             x.SourceLabel==input.Source.Trim() && (input.Grain=="company" ? x.UnitId==null : x.UnitId!=null),ct);
        if(!await db.Set<MetricDefinition>().AnyAsync(x=>x.TenantId==tenantId && x.Id==input.DefinitionId,ct) || !hasObservation)
            return ValidationProblem("Cadastre uma observação com a origem e granularidade informadas.");
        var key=$"interpretation:{tenantId}:{input.DefinitionId}:{input.Category}:{input.Grain}:{input.Source.Trim()}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))",ct);
        var version=await db.Database.SqlQuery<int>($"""
          SELECT coalesce(max(version),0)::int+1 AS "Value" FROM hub_client.metric_interpretations
          WHERE tenant_id={tenantId} AND definition_id={input.DefinitionId} AND category={input.Category}
            AND grain={input.Grain} AND source={input.Source.Trim()}
          """).SingleAsync(ct);
        var id=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.metric_interpretations
            (id,tenant_id,definition_id,category,grain,source,description,formula_reference,version,approved_by)
          VALUES ({id},{tenantId},{input.DefinitionId},{input.Category},{input.Grain},{input.Source.Trim()},
            {input.Description.Trim()},CAST({input.FormulaReference} AS text),{version},{user.UserId})
          """,ct);
        await audit.RecordAsync(tenantId,user.UserId,"metric.interpretation_approved","metric_interpretation",id.ToString(),
            new AuditRequestContext(null,null,HttpContext.TraceIdentifier),input.Category,ct);
        return Ok(new { id,version });
    }
}
public sealed record InterpretationInput(Guid DefinitionId,string Category,string Grain,string Source,string Description,string? FormulaReference);
public sealed record MetricInterpretation(Guid Id,Guid DefinitionId,string Category,string Grain,string Source,string Description,
    string? FormulaReference,int Version,Guid ApprovedBy,DateTimeOffset CreatedAt);
public sealed record AlertInput(Guid InterpretationId,string Kind,string Comparison,decimal Threshold,string Reason,string NextStep);
public sealed record MetricAlertRule(Guid Id,Guid InterpretationId,string Kind,string Comparison,decimal Threshold,string Reason,string NextStep,Guid ApprovedBy);

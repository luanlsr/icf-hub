using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController, Authorize]
[Route("api/v1/tenants/{tenantId:guid}/commercial-observations")]
[ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public sealed class CommercialObservationsController(AppDbContext db, AccessService access, ICurrentUserContext user, AuditService audit) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(Guid tenantId, CancellationToken ct)
    {
        Membership membership;
        try { membership=await access.RequireMembershipAsync(tenantId,user.UserId,ct); }
        catch(UnauthorizedAccessException) { return StatusCode(403); }
        var global=membership.Role is MembershipRole.Owner or MembershipRole.Administrator or MembershipRole.Manager;
        var units=membership.UnitScopes.Select(x=>x.UnitId).ToArray();
        var rows=await db.Database.SqlQuery<CommercialObservation>($"""
          SELECT id AS "Id",definition_id AS "DefinitionId",unit_id AS "UnitId",grain AS "Grain",
            subject_key AS "SubjectKey",subject_label AS "SubjectLabel",source AS "Source",value AS "Value",
            period_start AS "PeriodStart",period_end AS "PeriodEnd",version AS "Version",
            entered_by AS "EnteredBy",created_at AS "CreatedAt"
          FROM hub_client.commercial_observations WHERE tenant_id={tenantId}
            AND ({global} OR unit_id=ANY({units})) ORDER BY created_at DESC
          """).ToListAsync(ct);
        return Ok(rows);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid tenantId, CommercialObservationInput input, CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenantId,user.UserId,ct); }
        catch(UnauthorizedAccessException) { return StatusCode(403); }
        static bool Text(string? s,int max)=>!string.IsNullOrWhiteSpace(s) && s.Trim().Length<=max;
        if(input.Grain is not ("seller" or "product") || !Text(input.SubjectKey,120) || !Text(input.SubjectLabel,160) ||
           !Text(input.Source,160) || input.PeriodEnd<input.PeriodStart || input.ExpectedVersion<0 ||
           Math.Abs(input.Value)>=10000000000000000m || decimal.Round(input.Value,8)!=input.Value) return BadRequest();
        if(!await db.BusinessUnits.AnyAsync(x=>x.TenantId==tenantId && x.Id==input.UnitId,ct) ||
           !await db.Set<MetricDefinition>().AnyAsync(x=>x.TenantId==tenantId && x.Id==input.DefinitionId,ct)) return NotFound();
        var key=input.SubjectKey.Trim();
        var source=input.Source.Trim();
        var lockKey=$"commercial:{tenantId}:{input.DefinitionId}:{input.UnitId}:{input.Grain}:{key}:{source}:{input.PeriodStart:yyyy-MM-dd}:{input.PeriodEnd:yyyy-MM-dd}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey},0))",ct);
        var version=await db.Database.SqlQuery<int>($"""
          SELECT coalesce(max(version),0)::int AS "Value" FROM hub_client.commercial_observations
          WHERE tenant_id={tenantId} AND definition_id={input.DefinitionId} AND unit_id={input.UnitId}
            AND grain={input.Grain} AND subject_key={key} AND source={source}
            AND period_start={input.PeriodStart} AND period_end={input.PeriodEnd}
          """).SingleAsync(ct);
        if(version!=input.ExpectedVersion) return Conflict(new {currentVersion=version});
        var id=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.commercial_observations(id,tenant_id,definition_id,unit_id,grain,subject_key,subject_label,
            source,value,period_start,period_end,version,entered_by)
          VALUES ({id},{tenantId},{input.DefinitionId},{input.UnitId},{input.Grain},{key},{input.SubjectLabel.Trim()},
            {source},{input.Value},{input.PeriodStart},{input.PeriodEnd},{version+1},{user.UserId})
          """,ct);
        await audit.RecordAsync(tenantId,user.UserId,"metric.commercial_observation_created","commercial_observation",id.ToString(),
          new AuditRequestContext(null,null,HttpContext.TraceIdentifier),input.Grain,ct);
        return Ok(new {id,version=version+1});
    }
}
public sealed record CommercialObservationInput(Guid DefinitionId,Guid UnitId,string Grain,string SubjectKey,string SubjectLabel,
    string Source,decimal Value,DateOnly PeriodStart,DateOnly PeriodEnd,int ExpectedVersion);
public sealed record CommercialObservation(Guid Id,Guid DefinitionId,Guid UnitId,string Grain,string SubjectKey,string SubjectLabel,
    string Source,decimal Value,DateOnly PeriodStart,DateOnly PeriodEnd,int Version,Guid EnteredBy,DateTimeOffset CreatedAt);

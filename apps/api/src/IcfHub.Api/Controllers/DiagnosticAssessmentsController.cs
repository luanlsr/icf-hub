using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController,Authorize]
[Route("api/v1/tenants/{tenantId:guid}/diagnostics/{diagnosticId:guid}/assessments")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class DiagnosticAssessmentsController(AppDbContext db,AccessService access,ICurrentUserContext user,AuditService audit) : ControllerBase
{
    private async Task<bool> Visible(Guid tenant,Guid diagnostic,CancellationToken ct)
    {
        var member=await access.RequireMembershipAsync(tenant,user.UserId,ct);
        var global=AccessPolicy.CanManageTenant(member);
        var units=member.UnitScopes.Select(x=>x.UnitId).ToArray();
        return await db.Set<Diagnostic>().AnyAsync(x=>x.TenantId==tenant && x.Id==diagnostic &&
          (global || (x.UnitId.HasValue && units.Contains(x.UnitId.Value))),ct);
    }
    [HttpGet]
    public async Task<IActionResult> List(Guid tenantId,Guid diagnosticId,CancellationToken ct)
    {
        if(!await Visible(tenantId,diagnosticId,ct)) return NotFound();
        var assessments=await db.Database.SqlQuery<AssessmentView>($"""
          SELECT id AS "Id",run_id AS "RunId",dimension_id AS "DimensionId",kind AS "Kind",source AS "Source",
            detail AS "Detail",actor_id AS "ActorId",created_at AS "CreatedAt",question_id AS "QuestionId"
          FROM hub_client.diagnostic_assessments WHERE tenant_id={tenantId} AND diagnostic_id={diagnosticId} ORDER BY created_at DESC
          """).ToListAsync(ct);
        var publications=await db.Database.SqlQuery<PublicationView>($"""
          SELECT id AS "Id",review_id AS "ReviewId",actor_id AS "ActorId",reason AS "Reason",created_at AS "CreatedAt",priority_id AS "PriorityId"
          FROM hub_client.diagnostic_publications WHERE tenant_id={tenantId} AND diagnostic_id={diagnosticId} ORDER BY created_at DESC
          """).ToListAsync(ct);
        return Ok(new {assessments,publications});
    }
    private async Task<bool> Manager(Guid tenant,CancellationToken ct)
    {
        try { await access.RequireTenantManagerAsync(tenant,user.UserId,ct); return true; }
        catch(UnauthorizedAccessException) { return false; }
    }
    private static bool Text(string? s,int max)=>!string.IsNullOrWhiteSpace(s) && s.Trim().Length<=max;
    [HttpPost]
    public async Task<IActionResult> Add(Guid tenantId,Guid diagnosticId,AssessmentInput input,CancellationToken ct)
    {
        if(!await Manager(tenantId,ct)) return StatusCode(403);
        if(input.Kind is not ("support" or "counter" or "no-counter") || !Text(input.Source,500) || !Text(input.Detail,2000)) return BadRequest();
        if(!await db.Set<DiagnosticRun>().AnyAsync(x=>x.TenantId==tenantId && x.Id==input.RunId && x.DiagnosticId==diagnosticId && x.Status=="completed",ct) ||
          !await db.Set<DimensionScore>().AnyAsync(x=>x.TenantId==tenantId && x.DiagnosticRunId==input.RunId && x.DimensionId==input.DimensionId,ct))
          return NotFound();
        if(input.QuestionId.HasValue && !await (from q in db.Set<DiagnosticQuestion>()
          join d in db.Set<Diagnostic>() on q.DiagnosticTemplateId equals d.DiagnosticTemplateId
          where d.TenantId==tenantId && d.Id==diagnosticId && q.Id==input.QuestionId && q.DimensionId==input.DimensionId select q.Id).AnyAsync(ct))
          return BadRequest();
        var lockKey=$"diagnostic-review:{tenantId}:{diagnosticId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({lockKey},0))",ct);
        var id=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.diagnostic_assessments(id,tenant_id,diagnostic_id,run_id,dimension_id,kind,source,detail,actor_id,question_id)
          VALUES ({id},{tenantId},{diagnosticId},{input.RunId},{input.DimensionId},{input.Kind},{input.Source.Trim()},{input.Detail.Trim()},{user.UserId},CAST({input.QuestionId} AS uuid))
          """,ct);
        await audit.RecordAsync(tenantId,user.UserId,"diagnostic.assessed","assessment",id.ToString(),
          new AuditRequestContext(null,null,HttpContext.TraceIdentifier),input.Kind,ct);
        return Ok(new {id});
    }
    [HttpPost("publish")]
    public async Task<IActionResult> Publish(Guid tenantId,Guid diagnosticId,PublishAssessment input,CancellationToken ct)
    {
        if(!await Manager(tenantId,ct)) return StatusCode(403);
        if(!input.Confirmed || !Text(input.Reason,2000)) return BadRequest();
        var key=$"diagnostic-review:{tenantId}:{diagnosticId}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key},0))",ct);
        var approved=await db.Database.SqlQuery<Guid?>($"""
          SELECT CASE WHEN decision='approved' THEN id ELSE NULL END AS "Value"
          FROM hub_client.diagnostic_review_versions WHERE tenant_id={tenantId} AND diagnostic_id={diagnosticId}
          ORDER BY version DESC LIMIT 1
          """).ToListAsync(ct);
        if(approved.FirstOrDefault() is not Guid review || review!=input.ReviewId) return Conflict();
        var unchanged=await db.Database.SqlQuery<bool>($"""
          SELECT EXISTS(
            SELECT 1 FROM hub_client.diagnostic_review_versions r
            WHERE r.tenant_id={tenantId} AND r.diagnostic_id={diagnosticId} AND r.id={review}
              AND r.assessment_ids IS NOT NULL
              AND r.assessment_ids=ARRAY(SELECT a.id FROM hub_client.diagnostic_assessments a
                WHERE a.tenant_id=r.tenant_id AND a.diagnostic_id=r.diagnostic_id AND a.run_id=r.run_id ORDER BY a.id)
          ) AS "Value"
          """).SingleAsync(ct);
        if(!unchanged) return Conflict("As evidências mudaram. Registre uma nova revisão antes de publicar.");
        var priority=(await db.Database.SqlQuery<Guid>($"""
          SELECT p.id AS "Value" FROM hub_client.diagnostic_priorities p
          JOIN hub_client.diagnostic_review_versions r ON r.tenant_id=p.tenant_id AND r.diagnostic_id=p.diagnostic_id AND r.run_id=p.run_id
          WHERE r.tenant_id={tenantId} AND r.diagnostic_id={diagnosticId} AND r.id={review}
            AND p.id=r.priority_id AND p.version=(SELECT max(p2.version) FROM hub_client.diagnostic_priorities p2
              WHERE p2.tenant_id=r.tenant_id AND p2.diagnostic_id=r.diagnostic_id AND p2.run_id=r.run_id)
          ORDER BY p.version DESC LIMIT 1
          """).ToListAsync(ct)).Select(x=>(Guid?)x).FirstOrDefault();
        if(priority is null) return Conflict("Selecione uma prioridade para o mesmo resultado antes de publicar.");
        var exists=await db.Database.SqlQuery<bool>($"""
          SELECT EXISTS(SELECT 1 FROM hub_client.diagnostic_publications WHERE tenant_id={tenantId} AND review_id={review}) AS "Value"
          """).SingleAsync(ct);
        if(exists) return NoContent();
        var id=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_client.diagnostic_publications(id,tenant_id,diagnostic_id,review_id,actor_id,reason,priority_id)
          VALUES ({id},{tenantId},{diagnosticId},{review},{user.UserId},{input.Reason.Trim()},{priority.Value})
          """,ct);
        await audit.RecordAsync(tenantId,user.UserId,"diagnostic.published","diagnostic",diagnosticId.ToString(),
          new AuditRequestContext(null,null,HttpContext.TraceIdentifier),review.ToString(),ct);
        return Ok(new {id});
    }
}
public sealed record AssessmentInput(Guid RunId,Guid DimensionId,string Kind,string Source,string Detail,Guid? QuestionId=null);
public sealed record PublishAssessment(Guid ReviewId,string Reason,bool Confirmed);
public sealed record AssessmentView(Guid Id,Guid RunId,Guid DimensionId,string Kind,string Source,string Detail,Guid ActorId,DateTimeOffset CreatedAt,Guid? QuestionId);
public sealed record PublicationView(Guid Id,Guid ReviewId,Guid ActorId,string Reason,DateTimeOffset CreatedAt,Guid? PriorityId);

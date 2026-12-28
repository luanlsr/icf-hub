using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController,Authorize]
[Route("api/v1/management/connection-decisions")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class ConnectionDecisionsController(AppDbContext db,ICurrentUserContext user) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if(!await EngagementService.CatalogAdmin(db,ct)) return StatusCode(403);
        return Ok(await db.Database.SqlQuery<ConnectionDecision>($"""
          SELECT id AS "Id",area AS "Area",provider AS "Provider",access_model AS "AccessModel",scopes AS "Scopes",
            evidence AS "Evidence",fallback AS "Fallback",decision AS "Decision",version AS "Version",actor_id AS "ActorId",
            created_at AS "CreatedAt",sales_decision_id AS "SalesDecisionId" FROM hub_management.connection_decisions ORDER BY area,version DESC
          """).ToListAsync(ct));
    }
    [HttpPost]
    public async Task<IActionResult> Record(ConnectionDecisionInput input,CancellationToken ct)
    {
        if(!await EngagementService.CatalogAdmin(db,ct)) return StatusCode(403);
        static bool Text(string? s,int max)=>!string.IsNullOrWhiteSpace(s) && s.Trim().Length<=max;
        if(input.Area is not ("sales" or "media") || input.Decision is not ("proposed" or "approved" or "deferred") ||
          !input.Confirmed || !Text(input.Provider,160) || !Text(input.AccessModel,500) || !Text(input.Scopes,2000) ||
          !Text(input.Evidence,2000) || !Text(input.Fallback,2000)) return BadRequest();
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(74120632)",ct);
        Guid? salesId=null;
        if(input.Area=="media")
        {
            var sales=await db.Database.SqlQuery<SalesDecision>($"""
              SELECT id AS "Id",decision AS "Decision" FROM hub_management.connection_decisions WHERE area='sales' ORDER BY version DESC LIMIT 1
              """).ToListAsync(ct);
            if(sales.Count==0 || sales[0].Decision=="proposed") return Conflict("Registre primeiro a decisão de vendas.");
            salesId=sales[0].Id;
        }
        var version=await db.Database.SqlQuery<int>($"""
          SELECT coalesce(max(version),0)::int+1 AS "Value" FROM hub_management.connection_decisions WHERE area={input.Area}
          """).SingleAsync(ct);
        var id=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.connection_decisions(id,area,provider,access_model,scopes,evidence,fallback,decision,version,actor_id,sales_decision_id)
          VALUES ({id},{input.Area},{input.Provider.Trim()},{input.AccessModel.Trim()},{input.Scopes.Trim()},
            {input.Evidence.Trim()},{input.Fallback.Trim()},{input.Decision},{version},{user.UserId},CAST({salesId} AS uuid))
          """,ct);
        return Ok(new {id,version});
    }
}
public sealed record ConnectionDecisionInput(string Area,string Provider,string AccessModel,string Scopes,string Evidence,string Fallback,string Decision,bool Confirmed);
public sealed record ConnectionDecision(Guid Id,string Area,string Provider,string AccessModel,string Scopes,string Evidence,string Fallback,string Decision,int Version,Guid ActorId,DateTimeOffset CreatedAt,Guid? SalesDecisionId);
public sealed record SalesDecision(Guid Id,string Decision);

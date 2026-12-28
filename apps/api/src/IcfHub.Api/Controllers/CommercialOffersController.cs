using IcfHub.Application;
using IcfHub.Domain;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IcfHub.Api.Controllers;

[ApiController,Authorize]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class CommercialOffersController(AppDbContext db,ICurrentUserContext user,AccessService access) : ControllerBase
{
    private Task<List<OfferView>> Rows(CancellationToken ct) => db.Database.SqlQuery<OfferView>($"""
      SELECT o.id AS "Id",o.plan_version_id AS "PlanVersionId",p."Name" AS "PlanName",o.audience AS "Audience",
        o.conditions AS "Conditions",o.currency AS "Currency",o.price AS "Price",o.effective_from AS "EffectiveFrom",
        o.effective_until AS "EffectiveUntil",o.approved_by AS "ApprovedBy"
      FROM hub_catalog.commercial_offers o JOIN hub_catalog.subscription_plan_versions v ON v."Id"=o.plan_version_id
      JOIN hub_catalog.subscription_plans p ON p."Id"=v."SubscriptionPlanId" ORDER BY o.effective_from DESC
      """).ToListAsync(ct);
    [HttpGet("api/v1/management/catalog/offers")]
    public async Task<IActionResult> List(CancellationToken ct) =>
      await EngagementService.CatalogAdmin(db,ct) ? Ok(await Rows(ct)) : StatusCode(403);
    [HttpGet("api/v1/tenants/{tenantId:guid}/offers")]
    public async Task<IActionResult> Current(Guid tenantId,CancellationToken ct)
    {
        try { await access.RequireMembershipAsync(tenantId,user.UserId,ct); }
        catch(UnauthorizedAccessException) { return StatusCode(403); }
        return Ok((await Rows(ct)).Where(x=>x.EffectiveFrom<=DateOnly.FromDateTime(DateTime.UtcNow) &&
          (!x.EffectiveUntil.HasValue || x.EffectiveUntil>=DateOnly.FromDateTime(DateTime.UtcNow))));
    }
    [HttpPost("api/v1/management/catalog/offers")]
    public async Task<IActionResult> Approve(OfferInput input,CancellationToken ct)
    {
        if(!await EngagementService.CatalogAdmin(db,ct)) return StatusCode(403);
        static bool Text(string? s,int max)=>!string.IsNullOrWhiteSpace(s) && s.Trim().Length<=max;
        if(!input.Confirmed || !Text(input.Audience,500) || !Text(input.Conditions,2000) ||
          input.Currency is not ("BRL" or "USD" or "EUR") || input.Price<0 || input.Price>=10000000000000000m ||
          decimal.Round(input.Price,2)!=input.Price || input.EffectiveFrom==default || input.EffectiveUntil<input.EffectiveFrom) return BadRequest();
        if(!await db.Set<SubscriptionPlanVersion>().AnyAsync(v=>v.Id==input.PlanVersionId && v.PublishedAt!=null,ct)) return NotFound();
        var id=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_catalog.commercial_offers(id,plan_version_id,audience,conditions,currency,price,effective_from,effective_until,approved_by)
          VALUES ({id},{input.PlanVersionId},{input.Audience.Trim()},{input.Conditions.Trim()},{input.Currency},{input.Price},
            {input.EffectiveFrom},CAST({input.EffectiveUntil} AS date),{user.UserId})
          """,ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
          INSERT INTO hub_management.catalog_publications(id,actor_id,kind,resource_id)
          VALUES ({Guid.NewGuid()},{user.UserId},'commercial_offer',{id})
          """,ct);
        return Ok(new {id});
    }
}
public sealed record OfferInput(Guid PlanVersionId,string Audience,string Conditions,string Currency,decimal Price,
    DateOnly EffectiveFrom,DateOnly? EffectiveUntil,bool Confirmed);
public sealed record OfferView(Guid Id,Guid PlanVersionId,string PlanName,string Audience,string Conditions,string Currency,
    decimal Price,DateOnly EffectiveFrom,DateOnly? EffectiveUntil,Guid ApprovedBy);

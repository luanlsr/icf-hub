using IcfHub.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace IcfHub.Api;

public sealed class TenantRequestFilter(
    ICurrentUserContext currentUser, AccessService access, IRequestDataScope scope,
    ILogger<TenantRequestFilter>? logger = null, IServiceScopeFactory? scopes = null) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IdentityEndpointAttribute>().Any())
        {
            await next();
            return;
        }
        if (!currentUser.IsAuthenticated || currentUser.UserId == Guid.Empty)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        Guid? tenantId = null;
        if (context.RouteData.Values.TryGetValue("tenantId", out var routeTenant))
        {
            if (!Guid.TryParse(routeTenant?.ToString(), out var parsedTenant) || parsedTenant == Guid.Empty)
            {
                context.Result = new BadRequestObjectResult(new ProblemDetails { Title = "Empresa inválida." });
                return;
            }

            tenantId = parsedTenant;
        }

        await using var requestScope = scope;
        await requestScope.BeginAsync(tenantId, currentUser.UserId, context.HttpContext.RequestAborted);
        // RLS needs transaction-local tenant/user values for the membership lookup.
        // The requested tenant is only a candidate until this server-side check succeeds.
        var memberValidated = false;
        if (tenantId.HasValue && !context.ActionDescriptor.EndpointMetadata.OfType<InvitationAcceptanceAttribute>().Any()
            && !context.ActionDescriptor.EndpointMetadata.OfType<SupportReadAttribute>().Any()
            && !context.ActionDescriptor.EndpointMetadata.OfType<ManagementAccessAttribute>().Any())
        {
            try
            {
                await access.RequireMembershipAsync(tenantId.Value, currentUser.UserId, context.HttpContext.RequestAborted);
                memberValidated = true;
            }
            catch (UnauthorizedAccessException)
            {
                logger?.LogWarning("Tenant access denied for actor {ActorUserId}, tenant {TenantId}, request {TraceId}.",
                    currentUser.UserId, tenantId.Value, context.HttpContext.TraceIdentifier);
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }
        }
        var executed = await next();
        if (executed.Exception is not null || executed.Canceled) return;
        var status = (executed.Result as StatusCodeResult)?.StatusCode ?? (executed.Result as IStatusCodeActionResult)?.StatusCode
            ?? context.HttpContext.Response.StatusCode;
        if (status == 403 && memberValidated && scopes is not null)
        {
            // Roll back and release the request connection before opening the audit scope.
            await requestScope.DisposeAsync();
            try
            {
                await PrivacyDenials.Record(scopes, tenantId!.Value, currentUser.UserId,
                    context.ActionDescriptor.Id, context.HttpContext.RequestAborted);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            { logger?.LogWarning("Falha ao registrar acesso negado. Tipo {ErrorType}.", e.GetType().Name); }
        }
        if (status < StatusCodes.Status400BadRequest)
            await requestScope.CommitAsync(context.HttpContext.RequestAborted);
    }
}

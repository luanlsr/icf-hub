using System.ComponentModel.DataAnnotations;
using IcfHub.Infrastructure;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace IcfHub.Api.Controllers;

[ApiController]
[IdentityEndpoint]
[Route("api/v1/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(SignInManager<HubIdentityUser> signIn, UserManager<HubIdentityUser> users,
    IAntiforgery antiforgery, RegistrationService registration, PasswordRecoveryService recovery) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        await recovery.RequestAsync(request.Email, cancellationToken);
        return Accepted(new { message = "Se houver uma conta elegível, você receberá as instruções de recuperação." });
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        if (!await recovery.ResetAsync(request.UserId, request.Token, request.Password))
            return Problem(statusCode: 400, title: "Não foi possível redefinir a senha. Confira o link e os requisitos da nova senha.");
        return NoContent();
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!await registration.RegisterAsync(request.Email, request.Password, cancellationToken))
            return Problem(statusCode: 400, title: "Confira o e-mail e os requisitos da senha: mínimo de 12 caracteres, maiúscula, minúscula, número e símbolo.");
        return Accepted(new { message = "Se o cadastro puder ser realizado, você receberá as instruções de confirmação." });
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(ConfirmEmailRequest request)
    {
        var user = await users.FindByIdAsync(request.UserId.ToString());
        if (user is null || user.EmailConfirmed || !(await users.ConfirmEmailAsync(user, request.Token)).Succeeded)
            return Problem(statusCode: 400, title: "Não foi possível confirmar o e-mail com os dados informados.");
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("csrf")]
    public IActionResult Csrf() => Ok(new { token = antiforgery.GetAndStoreTokens(HttpContext).RequestToken });

    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is not null)
        {
            var result = await signIn.PasswordSignInAsync(user, request.Password, isPersistent: false, lockoutOnFailure: true);
            if (result.Succeeded) return NoContent();
        }
        return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Não foi possível entrar com os dados informados.");
    }

    [Authorize]
    [HttpGet("session")]
    public async Task<IActionResult> Session()
    {
        var user = await users.GetUserAsync(User);
        return user is null ? Unauthorized() : Ok(new { user.Id, user.Email, user.EmailConfirmed });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return NoContent();
    }
}

public sealed record LoginRequest([Required, EmailAddress, MaxLength(320)] string Email, [Required] string Password);
public sealed record RegisterRequest([Required, EmailAddress, MaxLength(256)] string Email, [Required, MaxLength(256)] string Password);
public sealed record ConfirmEmailRequest(Guid UserId, [Required, MaxLength(4096)] string Token);
public sealed record ForgotPasswordRequest([Required, EmailAddress, MaxLength(256)] string Email);
public sealed record ResetPasswordRequest(Guid UserId, [Required, MaxLength(4096)] string Token, [Required, MaxLength(256)] string Password);

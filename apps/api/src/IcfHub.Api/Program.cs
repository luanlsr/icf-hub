using IcfHub.Application;
using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? string.Empty)
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Where(origin => Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http")
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();
if (allowedOrigins.Length > 0)
    builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var platformPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(platformPort))
{
    if (!int.TryParse(platformPort, out var port) || port is < 1 or > 65535)
        throw new InvalidOperationException("PORT deve ser uma porta TCP válida.");
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<IcfHub.Api.TenantRequestFilter>();
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddScoped<IcfHub.Api.TenantRequestFilter>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserContext, IcfHub.Api.DemoCurrentUserContext>();
builder.Services.AddScoped<AccessService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<PasswordRecoveryService>();
builder.Services.AddScoped<InvitationService>();
builder.Services.AddScoped<IcfHub.Api.MetricImportProcessor>();
builder.Services.AddScoped<IcfHub.Api.MetricFileValidator>();
builder.Services.AddScoped<IcfHub.Api.MetricValidationProcessor>();
builder.Services.AddHostedService<IcfHub.Api.MetricImportWorker>();
builder.Services.AddScoped<IcfHub.Api.ProvisionalDiagnosticProcessor>();
builder.Services.AddHostedService<IcfHub.Api.DiagnosticWorker>();
builder.Services.AddScoped<IcfHub.Api.CoachProcessor>();
builder.Services.AddHostedService<IcfHub.Api.CoachWorker>();
builder.Services.AddHostedService<IcfHub.Api.PrivacyRetentionWorker>();
builder.Services.AddScoped<IcfHub.Api.WorkAutomationService>();
builder.Services.AddHostedService<IcfHub.Api.WorkScheduleWorker>();

var connectionString = builder.Configuration.GetConnectionString("IcfHub")
    ?? throw new InvalidOperationException("Defina ConnectionStrings__IcfHub com a conta runtime sem privilégios de migração.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddDbContext<AccountDbContext>(options => options.UseNpgsql(connectionString,
    postgres => postgres.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));
builder.Services.AddIdentityCore<HubIdentityUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
    options.Password.RequiredLength = 12;
}).AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<AccountDbContext>()
    .AddSignInManager().AddDefaultTokenProviders().AddClaimsPrincipalFactory<IcfHub.Api.HubPrincipalFactory>();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
// Revalidate the stamp on each request so a password reset revokes prior cookies.
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);
builder.Services.AddAuthorization();
var protection = builder.Services.AddDataProtection().SetApplicationName("ICFHub");
if (builder.Configuration["DataProtection:KeyPath"] is { Length: > 0 } keyPath)
    protection.PersistKeysToFileSystem(new DirectoryInfo(keyPath));
if (builder.Environment.IsDevelopment() &&
    builder.Configuration.GetValue<bool>("AccountMail:LocalCapture"))
{
    var frontend = IcfHub.Api.LocalAccountMail.ParseFrontend(builder.Configuration["AccountMail:FrontendUrl"]);
    var directory = Path.Combine(builder.Environment.ContentRootPath, ".account-mail");
    builder.Services.AddSingleton(new IcfHub.Api.LocalAccountMail(frontend, directory));
    builder.Services.AddHostedService<IcfHub.Api.LocalAccountMailWorker>();
}
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__Host-icfhub-session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = false;
    options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = 401; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "__Host-icfhub-csrf";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("auth-login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
builder.Services.AddScoped<IAccessRepository, EfAccessRepository>();
builder.Services.AddScoped<IAuditWriter, EfAuditWriter>();
builder.Services.AddScoped<IRequestDataScope, PostgresRequestDataScope>();

var app = builder.Build();
// Railway terminates TLS at its edge and forwards HTTP to the container.
// Liveness does not certify database readiness or authentication completion.
app.MapGet("/health/live", () => Results.Ok(new { status = "ok" }));
app.MapGet("/health/ready", async (AppDbContext db, CancellationToken cancellationToken) =>
{
    try
    {
        return await db.Database.CanConnectAsync(cancellationToken)
            ? Results.Ok(new { status = "ready" })
            : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
    catch
    {
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
});
if (app.Environment.IsDevelopment()) app.UseHttpsRedirection();
if (allowedOrigins.Length > 0) app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();

public partial class Program { }

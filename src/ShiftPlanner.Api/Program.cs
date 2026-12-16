using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShiftPlanner.Api.Authentication;
using ShiftPlanner.Api.Authorization;
using ShiftPlanner.Api.Middleware;
using ShiftPlanner.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default (set via env var).");

// issue #111: the "Jwt" config section is bound once into a strongly-typed JwtOptions instead of
// three independent IConfiguration["Jwt:..."] indexer reads scattered across this file and
// JwtTokenFactory — a typo in a key name now fails to compile against JwtOptions' properties
// rather than silently reading null at runtime.
//
// AddJwtBearer's TokenValidationParameters below are needed while *building* the DI container
// (before builder.Build() runs, so before any IOptions<T> can be resolved) — so this reads
// directly off builder.Configuration here, using the same "Jwt" section/key names JwtOptions
// itself binds from via services.AddOptions<JwtOptions>() further down, and the same
// JwtOptionsValidator so a missing/blank key fails exactly as loudly here as it would via
// IOptions<JwtOptions> elsewhere (e.g. in JwtTokenFactory via AuthController).
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var jwtValidationResult = new JwtOptionsValidator().Validate(null, jwtOptions);
if (jwtValidationResult.Failed)
    throw new InvalidOperationException(string.Join(" ", jwtValidationResult.Failures));

builder.Services.AddHttpContextAccessor();
// AuditSaveChangesInterceptor is stateless over the request-scoped IHttpContextAccessor (itself
// a singleton backed by AsyncLocal), so it's safe to share as a singleton across DbContext
// instances rather than constructing one per request.
builder.Services.AddSingleton<AuditSaveChangesInterceptor>();
builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
    options.UseNpgsql(connectionString)
        .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>()));

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequiredLength = 12;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey))
        };
        // Access and refresh tokens are both self-contained JWTs (JwtTokenFactory) distinguished
        // only by a "token_use" claim — without this check, a refresh token satisfies the same
        // signature/issuer/audience/lifetime checks as an access token and would work as a Bearer
        // token against every protected endpoint (issue #71).
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var tokenUse = context.Principal?.FindFirstValue("token_use");
                if (tokenUse != "access")
                    context.Fail("Token is not an access token.");
                return Task.CompletedTask;
            },
        };
    })
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName, _ => { });

// The DI-bound counterpart of the early jwtOptions binding above — same "Jwt" section/key
// names, resolved as IOptions<JwtOptions> by AuthController/JwtTokenFactory instead of reading
// IConfiguration directly. ValidateOnStart() re-runs JwtOptionsValidator (registered as
// IValidateOptions<JwtOptions> so both binding paths share the same check) against this
// binding too, once the host starts — belt-and-suspenders with the throw above, which already
// covers the earliest possible failure point.
builder.Services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateOnStart();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Staff", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser());

    options.AddPolicy("ExternalApi", policy => policy
        .AddAuthenticationSchemes(ApiKeyAuthenticationHandler.SchemeName)
        .RequireAuthenticatedUser());

    options.AddPolicy("ApiRead", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationHandler.SchemeName)
        .RequireAuthenticatedUser());

    // readme.md §23: Admin covers Stammdaten (Team/ShiftType) + Benutzer/API-Keys; Manager
    // covers Planung/Mitarbeiter (Employee/Contract) — and, since roles aren't hierarchical
    // data but Admin is still "manages everything", Admin can do Manager's writes too.
    options.AddPolicy("AdminWrite", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationHandler.SchemeName)
        .RequireAuthenticatedUser()
        .AddRequirements(new ApiWriteRequirement("Admin")));

    options.AddPolicy("ManagerWrite", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationHandler.SchemeName)
        .RequireAuthenticatedUser()
        .AddRequirements(new ApiWriteRequirement("Admin", "Manager")));
});
builder.Services.AddSingleton<IAuthorizationHandler, ApiWriteRequirementHandler>();

builder.Services.AddRateLimiter(options =>
{
    // 429, not the middleware's default 503: a throttled login isn't the server being down.
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("auth", limiterOptions =>
    {
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.PermitLimit = 10;
    });
});

var frontendOrigin = builder.Configuration["Cors:FrontendOrigin"];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (!string.IsNullOrWhiteSpace(frontendOrigin))
            policy.WithOrigins(frontendOrigin).AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// The generated spec is also the Firewizz request policy (deploy/firewizz/openapi.json):
// non-nullable strings must not be published as nullable, and record-parameter validation
// limits must reach the schema (Swashbuckle alone only reads property attributes).
builder.Services.AddSwaggerGen(options =>
{
    options.SupportNonNullableReferenceTypes();
    // Swashbuckle labels uint (ShiftAssignment.RowVersion, Postgres xmin) as int32, whose range
    // Firewizz enforces: rowVersions past 2^31 would be blocked. Publish its real range instead.
    options.MapType<uint>(() => new Microsoft.OpenApi.Models.OpenApiSchema
    {
        Type = "integer", Format = "int64", Minimum = 0, Maximum = uint.MaxValue,
    });
    options.SchemaFilter<ShiftPlanner.Api.OpenApi.RecordParameterValidationSchemaFilter>();
    options.OperationFilter<ShiftPlanner.Api.OpenApi.ApiKeyHeaderOperationFilter>();
});

var app = builder.Build();

if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();

    // Three fixed roles, readme.md §23 — seeded here since this is already the
    // "prepare the database" step every deploy runs.
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Admin", "Manager", "Employee" })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
    return;
}

if (args.Contains("--seed-user"))
{
    // Bootstraps a Staff account (Admin or Manager) from env vars — there's no Benutzer
    // management endpoint yet (readme.md §23 gives that job to Admin, but the very first
    // account has no Admin to be created by, and nothing else creates a Manager either).
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var email = builder.Configuration["SeedUser:Email"]
        ?? throw new InvalidOperationException("Missing SeedUser:Email (set via env var).");
    var password = builder.Configuration["SeedUser:Password"]
        ?? throw new InvalidOperationException("Missing SeedUser:Password (set via env var).");
    var role = builder.Configuration["SeedUser:Role"]
        ?? throw new InvalidOperationException("Missing SeedUser:Role (Admin or Manager, set via env var).");

    if (await userManager.FindByEmailAsync(email) is null)
    {
        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        await userManager.AddToRoleAsync(user, role);
    }
    return;
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// First in the pipeline so it wraps every other middleware/controller below — see
// GlobalExceptionMiddleware's own comment for why this exists (a bare foreign-key-violation
// 500 with no body was the actual bug behind "delete fails with no significant error message").
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHsts();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Migrations stay an explicit --migrate step; but an unmigrated DB otherwise only shows up as
// 500s on first write (e.g. login hitting a missing RefreshTokens table), so say so at startup.
try
{
    using var scope = app.Services.CreateScope();
    var pending = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.GetPendingMigrations().ToList();
    if (pending.Count > 0)
        app.Logger.LogWarning("{Count} pending database migration(s), latest {Latest}: run the api with --migrate",
            pending.Count, pending[^1]);
}
catch (Exception e)
{
    app.Logger.LogWarning("Could not check for pending migrations: {Message}", e.Message);
}

app.Run();

// Top-level statements generate an internal `Program` class by default — made public+partial
// so ShiftPlanner.IntegrationTests can target it via WebApplicationFactory<Program> (issue #75).
public partial class Program;

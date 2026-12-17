
using Dataaccess.Audit;
using Dataaccess.Repository.UnitofWork;
using Dataaccess.Security;
using HospitalManagementSystemweb.Dataaccess.Data;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Global filters run in the order added:
    // SC-A02: an account with must_change_password (the seeded admin) changes its password first...
    options.Filters.Add<RequirePasswordChangeFilter>();
    // SC-A03: ...then staff (Admin, Doctor, Receptionist) must enable authenticator two-factor sign-in.
    options.Filters.Add<RequireAdminTwoFactorFilter>();

    // SC-INP-E04: Global CSRF protection for unsafe HTTP methods.
    options.Filters.Add<AutoValidateAntiforgeryTokenAttribute>();
});

// SC-F01 and SC-F05: Rate limiting policies for Member F.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // SC-F02 and SC-F03: Return HTTP 429 with Retry-After
    // and log rejected requests without sensitive information.
    options.OnRejected = (context, cancellationToken) =>
    {
        var response = context.HttpContext.Response;

        response.StatusCode = StatusCodes.Status429TooManyRequests;

        var retryAfterSeconds = 60;

        if (context.Lease.TryGetMetadata(
            MetadataName.RetryAfter, out var retryAfter))
        {
            retryAfterSeconds = Math.Max(
                1, (int)Math.Ceiling(retryAfter.TotalSeconds));
        }

        response.Headers["Retry-After"] = retryAfterSeconds.ToString();

        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("RateLimiting");

        logger.LogWarning(
            "Rate limit exceeded for {Method} {Path}. Request rejected with HTTP 429.",
            context.HttpContext.Request.Method,
            context.HttpContext.Request.Path);

        return ValueTask.CompletedTask;
    };

    // SC-F01: Sliding Window rate limit for patient retrieval.
    // Maximum 30 requests per client IP per minute.
    options.AddPolicy("PatientGetAll", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    // SC-F05: Token Bucket rate limit for appointment booking.
    // Maximum 5 requests per client IP per minute.
    options.AddPolicy("AppointmentBooking", httpContext =>
        RateLimitPartition.GetTokenBucketLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 5,
                TokensPerPeriod = 5,
                ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// SC-C01: AES-256-GCM provider — key from user-secrets / env (SC-C04), never from committed appsettings.
builder.Services.AddSingleton<IAesEncryptionProvider>(sp =>
{
    var key = builder.Configuration["Encryption:AesKey"]
        ?? throw new InvalidOperationException(
            "Encryption:AesKey is not configured. See docs/MemberC-LocalSecrets.md.");
    return new AesEncryptionProvider(key);
});

// SC-C03: require Encrypt=True; production forbids TrustServerCertificate=True.
var sqlConnection = builder.Configuration.GetConnectionString("DefaultConnection");
var sqlTlsWarning = SqlConnectionSecurity.EnsureCompliant(sqlConnection, builder.Environment);

// SC-D01..D05: audit logging
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditSaveChangesInterceptor>();
builder.Services.AddDbContext<MyCmsDbContext>((sp, options) => options.UseSqlServer(sqlConnection).AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>()));

// SC-A01: ASP.NET Core Identity with cookie authentication.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        // No email sender exists yet, so accounts are not email-confirmed (residual risk).
        options.SignIn.RequireConfirmedAccount = false;

        // SC-A02: password policy.
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredUniqueChars = 4;

        // SC-A02: lock the account for 15 minutes after 5 failed sign-ins.
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<MyCmsDbContext>()
    .AddDefaultTokenProviders()
    .AddPasswordValidator<CommonPasswordValidator>()
    // SC-A01: adds the patient_id claim (Document 01 section 8.4).
    .AddClaimsPrincipalFactory<AppUserClaimsPrincipalFactory>();

// SC-A01: point Identity's redirects at the AccountController in the User area
// (the defaults, /Account/..., do not match the {area}/{controller}/{action} route).
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/User/Account/Login";
    options.LogoutPath = "/User/Account/Logout";
    options.AccessDeniedPath = "/User/Account/AccessDenied";

    // SC-A04: harden the session cookie. Secure-only, so the app must be used over HTTPS.
    options.Cookie.Name = ".SIMS.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;

    // SC-A04: absolute lifetime of 8 hours from sign-in, checked before Identity's
    // security stamp check (which AddIdentity already put in OnValidatePrincipal).
    options.Events.OnSigningIn = AbsoluteSessionLimit.OnSigningIn;
    var securityStampCheck = options.Events.OnValidatePrincipal;
    options.Events.OnValidatePrincipal = async context =>
    {
        if (await AbsoluteSessionLimit.RejectIfExpiredAsync(context))
        {
            return;
        }
        await securityStampCheck(context);
    };
});

// SC-A04: check the security stamp on every request, so a cookie stops working as soon as
// the stamp changes (sign-out, password change, lockout, role change). Trade-off: one extra
// database read per request.
// Deliberate deviation from POL-AUTH-09 (which allows up to 5 minutes): stricter, so a
// revoked session never stays usable for the length of the interval.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
    // SC-A04: keep the sign-in time (and amr) when the principal is rebuilt.
    options.OnRefreshingPrincipal = AbsoluteSessionLimit.CopySignInClaims;
});

// SC-A01: default-deny. Every endpoint needs a signed-in user unless marked [AllowAnonymous].
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddScoped<IUnitofwork, UnitofworkClass>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.MaxDepth = 128; // Adjust the depth as needed
        options.JsonSerializerOptions.WriteIndented = true; // Optional: for better readability
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// SC-C05 / POL-CRYP-04: HSTS max-age >= 1 year + IncludeSubDomains (TH-C04).
// Supports Member A SC-A04 Secure cookies (CookieSecurePolicy.Always requires HTTPS).
builder.Services.AddHsts(options =>
{
    options.Preload = false;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
    // ASP.NET Core excludes localhost by default; clear so VT-C04 works on https://localhost.
    options.ExcludedHosts.Clear();
});

var app = builder.Build();

if (!string.IsNullOrEmpty(sqlTlsWarning))
{
    app.Logger.LogWarning("{SqlTlsWarning}", sqlTlsWarning);
}

// SC-A01: create roles (and the optional test admin from configuration).
await IdentitySeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.

// SC-INP-E05: Apply security headers globally.
app.UseMiddleware<SecurityHeadersMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    // Emit HSTS in Development so VT-C04 can verify the header on local HTTPS.
    app.UseHsts();
}

// SC-C05: force HTTPS (also required for SC-A04 Secure cookies).
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// SC-F01, SC-F02, SC-F03 and SC-F05: Apply endpoint rate limiting.
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{area=User}/{controller=Home}/{action=Index}/{id?}");

app.Run();

using Aprovo.Data;
using Aprovo.Models;
using Aprovo.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Microsoft.AspNetCore.Antiforgery;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers(options =>
{
    options.Filters.Add(new ProducesAttribute("application/json"));
}).AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Aprovo API", Version = "v1" });
    c.AddSecurityDefinition("cookieAuth", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Cookie,
        Name = ".AspNetCore.Cookies",
        Description = "Autenticación por cookie de ASP.NET Core Identity"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "cookieAuth" } }, Array.Empty<string>() }
    });
    var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
});

// SignalR
builder.Services.AddSignalR();

// EF Core + SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// Identity + Cookies
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager();

// Alinear esquema de cookie con Identity.Application
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
        options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
    })
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.Cookie.Name = ".Aprovo.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/forbidden";
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/swagger") || ctx.Request.Path.StartsWithSegments("/hubs"))
                { ctx.Response.StatusCode = StatusCodes.Status401Unauthorized; return Task.CompletedTask; }
                ctx.Response.Redirect(ctx.RedirectUri); return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/swagger") || ctx.Request.Path.StartsWithSegments("/hubs"))
                { ctx.Response.StatusCode = StatusCodes.Status403Forbidden; return Task.CompletedTask; }
                ctx.Response.Redirect(ctx.RedirectUri); return Task.CompletedTask;
            }
        };
    });

// Authorization + permission policies
builder.Services.AddPermissionPolicies();
// Remove global fallback policy to avoid protecting SPA routes like /login
// builder.Services.AddAuthorization(options => { options.FallbackPolicy = options.DefaultPolicy; });

// Antiforgery for SPA + API (CSRF)
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = ".Aprovo.AntiForgery"; // HttpOnly cookie (cookie token)
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
    options.SuppressXFrameOptionsHeader = false;
});

// Background services
builder.Services.AddHostedService<Aprovo.Services.AutoCompleteService>();

// Application services (server)
builder.Services.AddScoped<Aprovo.Services.Server.IRequestsService, Aprovo.Services.Server.RequestsService>();
builder.Services.AddScoped<Aprovo.Services.Server.IApprovalsService, Aprovo.Services.Server.ApprovalsService>();
builder.Services.AddScoped<Aprovo.Services.Server.IWarehouseService, Aprovo.Services.Server.WarehouseService>();
builder.Services.AddScoped<Aprovo.Services.PushService>();

var app = builder.Build();

// Dev pipeline + Swagger
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(o => { o.SwaggerEndpoint("/swagger/v1/swagger.json", "Aprovo API v1"); o.RoutePrefix = "swagger"; o.DisplayOperationId(); o.DisplayRequestDuration(); });
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// API exception handler -> ProblemDetails JSON
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api"), branch =>
{
    branch.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            var feature = context.Features.Get<IExceptionHandlerFeature>();
            var ex = feature?.Error;
            var status = StatusCodes.Status500InternalServerError;
            var title = "Se produjo un error en el servidor";
            if (ex is Microsoft.AspNetCore.Antiforgery.AntiforgeryValidationException)
            {
                status = StatusCodes.Status400BadRequest;
                title = "Solicitud inválida (CSRF)";
            }
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = app.Environment.IsDevelopment() ? ex?.Message : null,
                Instance = context.Request.Path
            };
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = problem.Status.Value;
            await context.Response.WriteAsJsonAsync(problem);
        });
    });
});

app.UseAuthentication();
app.UseAuthorization();

// CSRF token issuance on GET /api and validation on unsafe methods
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    if (path.StartsWithSegments("/api"))
    {
        var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
        if (HttpMethods.IsGet(context.Request.Method))
        {
            var tokens = antiforgery.GetAndStoreTokens(context);
            // Emit JS-readable RequestToken cookie for SPA
            context.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions
            {
                HttpOnly = false,
                SameSite = SameSiteMode.Lax,
                Secure = true
            });
        }
        else if (!(path.StartsWithSegments("/api/auth") || path.StartsWithSegments("/swagger") || path.StartsWithSegments("/api/users") || HttpMethods.IsHead(context.Request.Method)))
        {
            await antiforgery.ValidateRequestAsync(context);
        }
    }
    await next();
});

// Serve Blazor WASM client
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

// Map Controllers
app.MapControllers();

// SignalR hubs
app.MapHub<Aprovo.Hubs.RequestsHub>("/hubs/requests");

// Fallback to client app
app.MapFallbackToFile("index.html");

// Apply EF Core migrations on startup (always)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Aprovo.Data.ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// Optional seeding (can be disabled via config)
var enableSeeding = builder.Configuration.GetValue<bool>("EnableSeeding", true);
if (enableSeeding)
{
    await Aprovo.Data.Seed.InitializeAsync(app.Services, app.Configuration);
}

app.Run();

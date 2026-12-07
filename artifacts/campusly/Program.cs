using global::Campusly.Data;
using global::Campusly.Models;
using global::Campusly.Services.Interfaces;
using global::Campusly.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.Exists(Path.Combine(AppContext.BaseDirectory, "wwwroot")) ? AppContext.BaseDirectory : null
});
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddSingleton(new DatabaseConfiguration(!string.IsNullOrWhiteSpace(connection)));
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection ?? "Server=not-configured;Database=Campusly;Integrated Security=true;Connect Timeout=1"));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "Campusly.Identity";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero);
builder.Services.AddControllersWithViews(options => options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddScoped<IRegistrationStore, EfRegistrationStore>();
builder.Services.AddScoped<IEventRepository, EfEventRepository>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<DiscoveryService>();
builder.Services.AddScoped<DbInitializer>();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Local Visual Studio runs use the framework's loopback proxy defaults.
    // Trust the managed preview proxy only when that hosting environment is present.
    if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("REPL_ID")))
    {
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    }
    options.ForwardLimit = 1;
});
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port)) builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
var app = builder.Build();

if (args.Contains("--migrate") || args.Contains("--seed"))
{
    if (string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection in appsettings.Development.json or local .NET User Secrets, and run in Development, before running database commands.");
    using var scope = app.Services.CreateScope();
    if (args.Contains("--migrate")) await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    if (args.Contains("--seed")) await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync();
    return;
}

app.UseForwardedHeaders();
var basePath = Environment.GetEnvironmentVariable("BASE_PATH")?.TrimEnd('/');
if (!string.IsNullOrEmpty(basePath)) app.UsePathBase(basePath);
if (!app.Environment.IsDevelopment()) app.UseHsts();
app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers.XFrameOptions = "SAMEORIGIN";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; img-src 'self' data: https:; style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net; font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net; script-src 'self'; form-action 'self'; base-uri 'self'; object-src 'none'";
    try { await next(); }
    catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException || ex is DatabaseUnavailableException)
    {
        // Do not log connection strings or SQL exception messages containing infrastructure details.
        app.Logger.LogWarning("SQL Server is not available. Request path: {Path}", context.Request.Path);
        if (context.Response.HasStarted) throw;
        context.Response.Clear();
        context.Response.StatusCode = 503;
        await new Microsoft.AspNetCore.Mvc.ViewResult { ViewName = "~/Views/Shared/DatabaseUnavailable.cshtml" }
            .ExecuteResultAsync(new Microsoft.AspNetCore.Mvc.ActionContext(context, new(), new()));
    }
    catch (Exception ex) when (!app.Environment.IsDevelopment())
    {
        app.Logger.LogError("Request failed with {ExceptionType} at {Path}", ex.GetType().Name, context.Request.Path);
        if (context.Response.HasStarted) throw;
        context.Response.Clear();
        context.Response.StatusCode = 500;
        await new Microsoft.AspNetCore.Mvc.ViewResult { ViewName = "~/Views/Shared/Error.cshtml" }
            .ExecuteResultAsync(new Microsoft.AspNetCore.Mvc.ActionContext(context, new(), new()));
    }
});
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        var users = context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await users.GetUserAsync(context.User);
        if (user is null || !user.IsActive)
        {
            await context.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>().SignOutAsync();
            context.Response.Redirect(context.Request.PathBase + "/Account/Login");
            return;
        }
    }
    await next();
});
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "running", databaseConfigured = !string.IsNullOrWhiteSpace(connection) }));
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();

public partial class Program { }

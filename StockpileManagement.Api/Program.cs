using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using StockpileManagement.Api.AppUsers.Entities;
using StockpileManagement.Api.AppUsers.Services;
using StockpileManagement.Api.Data;


var logger = LogManager.Setup().LoadConfigurationFromFile("nlog.config").GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Debug);
    builder.Host.UseNLog();
    builder.Services.AddControllers();
    builder.Services.AddDbContext<StockpileManagementContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("StockpileManagement")));
    builder.Services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();
    builder.Services.AddScoped<IApplicationUserService, ApplicationUserService>();
    
    IConfigurationSection cookieSection = builder.Configuration.GetSection("Authentication:Cookie");
    int expireDays = cookieSection.GetValue<int>("ExpireDays", 30);
    bool slidingExpiration = cookieSection.GetValue<bool>("SlidingExpiration", true);

    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
    {
        options.Cookie.Name = "StockpilesAuthCookie";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        
        options.ExpireTimeSpan = TimeSpan.FromDays(expireDays);
        options.SlidingExpiration = slidingExpiration;

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    });
    builder.Services.AddAuthorization();
    var app = builder.Build();

    app.UsePathBase("/stockpiles");
    app.UseRouting();
    app.UseStaticFiles();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapFallback("/api/{**path}", () => Results.NotFound());
    app.MapFallbackToFile("/{*path:nonfile}", "index.html");
    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    logger.Fatal(ex, "Host terminated unexpectedly.");
}
finally
{
    LogManager.Shutdown();
}
using NLog;
using NLog.Web;


var logger = LogManager.Setup().LoadConfigurationFromFile("nlog.config").GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Debug);
    builder.Host.UseNLog();
    builder.Services.AddControllers();
    var app = builder.Build();

    app.UsePathBase("/stockpiles");
    app.UseRouting();
    app.UseStaticFiles();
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
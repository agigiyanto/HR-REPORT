using HRReportServer.Business.AppSettings;
using HRReportServer.Repositories.Contexts;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace HRReportServer.WebApi.Extensions.Environments;

public static class ServiceDbContextPool
{
    public static void AddServicesDbContextPools(this IServiceCollection services)
    {
        //Read Configuration from appSettings.json
        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        //Initialize Logger
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(config)
            .CreateLogger();

        services.AddDbContextPool<HRReportContext>(
            option => option.UseSqlServer(
                config.GetConnectionString("HRReportConnection")
            )
        );

        var appConfig = new AppConfig();
        var appConfigSection = config.GetSection("AppConfig");
        appConfigSection.Bind(appConfig);
        services.AddSingleton(appConfig);
    } 
}
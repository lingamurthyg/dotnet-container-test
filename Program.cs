// ASP.NET Core Program Entry Point for Containerized Application
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

namespace SyntheticLegacyCZDotNetApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    
                    // FIXED: Configure Kestrel for container deployment
                    webBuilder.ConfigureKestrel(options =>
                    {
                        // Listen on port from environment variable or default to 8080
                        var port = int.TryParse(Environment.GetEnvironmentVariable("PORT"), out var p) ? p : 8080;
                        options.ListenAnyIP(port);
                    });
                })
                .ConfigureLogging(logging =>
                {
                    // FIXED: Configure logging for container stdout/stderr
                    logging.ClearProviders();
                    logging.AddConsole();
                    logging.AddDebug();
                    
                    // Set log level from environment variable
                    var logLevel = Environment.GetEnvironmentVariable("LOG_LEVEL") ?? "Information";
                    logging.SetMinimumLevel(Enum.Parse<LogLevel>(logLevel));
                });
    }
}

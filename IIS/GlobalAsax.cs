// RULE: cz-dotnet-0053 | Global.asax Dependencies - FIXED
// BLOCKER: blocker-27 - Migrated to ASP.NET Core Startup and Middleware
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.IIS
{
    // FIXED: Replace Application_Start with IHostedService
    public class ApplicationStartupService : IHostedService
    {
        private readonly ILogger<ApplicationStartupService> _logger;

        public ApplicationStartupService(ILogger<ApplicationStartupService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Application starting - equivalent to Global.asax Application_Start");
            // Application initialization logic here
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Application stopping - equivalent to Global.asax Application_End");
            // Application cleanup logic here
            return Task.CompletedTask;
        }
    }

    // FIXED: Replace Application_Error with exception handling middleware
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("An error occurred processing your request.");
            }
        }
    }

    // FIXED: Session_Start handled by session middleware configuration
    public static class GlobalAsaxExtensions
    {
        public static IApplicationBuilder UseGlobalAsaxEquivalents(this IApplicationBuilder app)
        {
            // FIXED: Use exception handling middleware instead of Application_Error
            app.UseMiddleware<GlobalExceptionMiddleware>();
            
            return app;
        }
    }
}

// RULE: cz-dotnet-0054 | HTTP Modules/Handlers - FIXED
// BLOCKER: blocker-12 - Migrated to ASP.NET Core Middleware
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.IIS
{
    // FIXED: Replace IHttpModule with ASP.NET Core Middleware
    public class LegacySecurityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LegacySecurityMiddleware> _logger;

        public LegacySecurityMiddleware(RequestDelegate next, ILogger<LegacySecurityMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // FIXED: Authentication logic in middleware instead of IHttpModule
            _logger.LogDebug("Security middleware processing request: {Path}", context.Request.Path);
            
            // Authentication logic here
            await OnAuth(context);
            
            await _next(context);
        }

        private Task OnAuth(HttpContext context)
        {
            // Authentication logic
            return Task.CompletedTask;
        }
    }

    // FIXED: Replace IRouteHandler with endpoint routing
    public static class ReportRouteExtensions
    {
        public static void MapReportRoutes(this Microsoft.AspNetCore.Routing.IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/legacy/report", async context =>
            {
                await context.Response.WriteAsync("legacy");
            });
        }
    }

    // FIXED: Replace IHttpHandler with minimal API endpoint or controller action
    public class LegacyHandler2
    {
        public static async Task HandleRequest(HttpContext context)
        {
            await context.Response.WriteAsync("legacy");
        }
    }
}

// RULE: cz-dotnet-0020 | IIS Dependencies - FIXED
// BLOCKER: blocker-13 - Migrated to ASP.NET Core Middleware
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.IIS
{
    // FIXED: Replace IHttpModule with ASP.NET Core Middleware
    public class RequestAuditMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestAuditMiddleware> _logger;

        public RequestAuditMiddleware(RequestDelegate next, ILogger<RequestAuditMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // FIXED: Track request timing in middleware
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                _logger.LogInformation("Request {Method} {Path} completed in {Duration}ms",
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }

    // FIXED: Replace IHttpHandler with endpoint handler
    public class LegacyHandler
    {
        private readonly ILogger<LegacyHandler> _logger;

        public LegacyHandler(ILogger<LegacyHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task ProcessRequest(HttpContext context)
        {
            // FIXED: No IIS ServerVariables - use environment variables
            var appName = Environment.GetEnvironmentVariable("APP_NAME") ?? "LegacyApp";
            _logger.LogInformation("Processing request in application: {AppName}", appName);
            
            // FIXED: Use context.Response.CompleteAsync() instead of Response.End()
            await context.Response.WriteAsync("Request processed");
            await context.Response.CompleteAsync();
        }
    }
}

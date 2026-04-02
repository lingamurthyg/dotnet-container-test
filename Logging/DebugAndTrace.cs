// RULE: cz-dotnet-0034 | Debug.WriteLine Usage - FIXED
// RULE: cz-dotnet-0035 | Trace Listeners - FIXED
// BLOCKER: blocker-4 - Replaced Debug/Trace with ILogger for container stdout/stderr
using System;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Logging
{
    public class DebugAndTrace
    {
        private readonly ILogger<DebugAndTrace> _logger;

        // FIXED: Inject ILogger for container-compatible logging
        public DebugAndTrace(ILogger<DebugAndTrace> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use ILogger instead of Debug.WriteLine
        public void LogDebug(string msg)
        {
            _logger.LogDebug("[DEBUG] {Message}", msg);
        }

        // FIXED: Use ILogger with structured logging
        public void LogDebugFormatted(string fmt, params object[] args)
        {
            _logger.LogDebug(fmt, args);
        }

        // FIXED: No file-based trace setup needed - ILogger outputs to stdout/stderr
        public void SetupFileTrace()
        {
            // Container logging is handled by ILogger configuration
            // Logs automatically go to stdout/stderr and are captured by container runtime
            _logger.LogInformation("Trace logging configured for container stdout/stderr");
        }

        // FIXED: No delimited listener needed - use structured logging
        public void AddDelimitedListener()
        {
            // Structured logging with ILogger provides better observability than CSV files
            _logger.LogInformation("Structured logging enabled for container observability");
        }

        // FIXED: Use ILogger.LogInformation
        public void TraceInfo(string msg)
        {
            _logger.LogInformation(msg);
        }

        // FIXED: Use ILogger.LogError
        public void TraceError(string err)
        {
            _logger.LogError(err);
        }
    }
}

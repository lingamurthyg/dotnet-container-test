// RULE: cz-dotnet-0032 | File-based Logging - FIXED
// BLOCKER: blocker-5 - Replaced file-based logging with ILogger for container stdout/stderr
using System;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Logging
{
    public class FileBasedLogging
    {
        private readonly ILogger<FileBasedLogging> _logger;

        // FIXED: Inject ILogger for container-compatible logging
        public FileBasedLogging(ILogger<FileBasedLogging> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use ILogger instead of StreamWriter to local file
        public void LogInfo(string msg)
        {
            _logger.LogInformation("[INFO] {Message}", msg);
        }

        // FIXED: Use ILogger.LogError instead of File.AppendAllText
        public void LogError(string msg)
        {
            _logger.LogError("[ERROR] {Message}", msg);
        }

        // FIXED: Use ILogger with timestamp - no need for rolling files
        public void LogToRollingFile(string msg)
        {
            // Container log aggregators handle log rotation and retention
            // ILogger automatically includes timestamps
            _logger.LogInformation("{Message}", msg);
        }
    }
}

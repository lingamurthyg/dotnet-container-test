// Environment Variable-based Configuration Service
// Container-native implementation using environment variables
using System;
using System.Collections.Generic;
using System.Linq;

namespace SyntheticLegacyCZDotNetApp.Services
{
    /// <summary>
    /// Container-native configuration service using environment variables.
    /// Replaces Windows Registry with environment-based configuration.
    /// For production, integrate with Azure App Configuration, AWS Parameter Store, or HashiCorp Vault.
    /// </summary>
    public class EnvironmentConfigurationService : IConfigurationService
    {
        private readonly Dictionary<string, string> _runtimeConfig = new Dictionary<string, string>();

        public string GetInstallPath()
        {
            return Environment.GetEnvironmentVariable("APP_INSTALL_PATH") ?? "/app";
        }

        public void SetLastRunTime(DateTime time)
        {
            _runtimeConfig["LastRun"] = time.ToString("o");
            // In production, persist to distributed cache (Redis) or cloud config service
            Console.WriteLine($"LastRunTime set to: {time:o}");
        }

        public DateTime? GetLastRunTime()
        {
            if (_runtimeConfig.TryGetValue("LastRun", out var value) && DateTime.TryParse(value, out var result))
            {
                return result;
            }
            
            var envValue = Environment.GetEnvironmentVariable("APP_LAST_RUN");
            if (!string.IsNullOrEmpty(envValue) && DateTime.TryParse(envValue, out var envResult))
            {
                return envResult;
            }
            
            return null;
        }

        public string GetLicenseKey()
        {
            // Read from environment variable or Kubernetes secret
            return Environment.GetEnvironmentVariable("APP_LICENSE_KEY") ?? string.Empty;
        }

        public string[] GetPlugins()
        {
            // Read comma-separated plugin list from environment variable
            var pluginsEnv = Environment.GetEnvironmentVariable("APP_PLUGINS");
            if (string.IsNullOrEmpty(pluginsEnv))
            {
                return Array.Empty<string>();
            }
            
            return pluginsEnv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                             .Select(p => p.Trim())
                             .ToArray();
        }

        public string GetValue(string key, string defaultValue = null)
        {
            // Check runtime config first
            if (_runtimeConfig.TryGetValue(key, out var value))
            {
                return value;
            }
            
            // Check environment variable with APP_ prefix
            var envKey = $"APP_{key.ToUpperInvariant().Replace(".", "_")}";
            return Environment.GetEnvironmentVariable(envKey) ?? defaultValue;
        }

        public void SetValue(string key, string value)
        {
            _runtimeConfig[key] = value;
            // In production, persist to distributed cache or cloud config service
            Console.WriteLine($"Configuration set: {key} = {value}");
        }
    }
}

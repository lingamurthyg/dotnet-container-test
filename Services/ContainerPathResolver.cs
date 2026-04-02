// Container-native Path Resolver Implementation
// Resolves all paths using environment variables for containerized deployments
using System;
using System.IO;

namespace SyntheticLegacyCZDotNetApp.Services
{
    /// <summary>
    /// Container-native implementation that resolves paths from environment variables.
    /// All paths are configurable via environment variables for Kubernetes/Docker deployments.
    /// </summary>
    public class ContainerPathResolver : IPathResolver
    {
        private readonly string _baseDataPath;
        private readonly string _baseBackupPath;
        private readonly string _baseArchivePath;
        private readonly string _baseReportsPath;
        private readonly string _baseConfigPath;
        private readonly string _baseLogsPath;
        private readonly string _baseTempPath;
        private readonly string _basePluginsPath;
        private readonly string _baseAppDataPath;
        private readonly string _baseUserDocsPath;

        public ContainerPathResolver()
        {
            // Read paths from environment variables with fallback defaults
            _baseDataPath = Environment.GetEnvironmentVariable("APP_DATA_PATH") ?? "/app/data";
            _baseBackupPath = Environment.GetEnvironmentVariable("APP_BACKUP_PATH") ?? "/app/backup";
            _baseArchivePath = Environment.GetEnvironmentVariable("APP_ARCHIVE_PATH") ?? "/app/archive";
            _baseReportsPath = Environment.GetEnvironmentVariable("APP_REPORTS_PATH") ?? "/app/reports";
            _baseConfigPath = Environment.GetEnvironmentVariable("APP_CONFIG_PATH") ?? "/app/config";
            _baseLogsPath = Environment.GetEnvironmentVariable("APP_LOGS_PATH") ?? "/app/logs";
            _baseTempPath = Environment.GetEnvironmentVariable("APP_TEMP_PATH") ?? "/tmp/legacyapp";
            _basePluginsPath = Environment.GetEnvironmentVariable("APP_PLUGINS_PATH") ?? "/app/plugins";
            _baseAppDataPath = Environment.GetEnvironmentVariable("APP_APPDATA_PATH") ?? "/app/appdata";
            _baseUserDocsPath = Environment.GetEnvironmentVariable("APP_USERDOCS_PATH") ?? "/app/documents";

            // Ensure directories exist
            EnsureDirectoryExists(_baseDataPath);
            EnsureDirectoryExists(_baseBackupPath);
            EnsureDirectoryExists(_baseArchivePath);
            EnsureDirectoryExists(_baseReportsPath);
            EnsureDirectoryExists(_baseConfigPath);
            EnsureDirectoryExists(_baseLogsPath);
            EnsureDirectoryExists(_baseTempPath);
            EnsureDirectoryExists(_basePluginsPath);
            EnsureDirectoryExists(_baseAppDataPath);
            EnsureDirectoryExists(_baseUserDocsPath);
        }

        private void EnsureDirectoryExists(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not create directory {path}: {ex.Message}");
            }
        }

        public string GetDataPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseDataPath : Path.Combine(_baseDataPath, relativePath);

        public string GetBackupPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseBackupPath : Path.Combine(_baseBackupPath, relativePath);

        public string GetArchivePath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseArchivePath : Path.Combine(_baseArchivePath, relativePath);

        public string GetReportsPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseReportsPath : Path.Combine(_baseReportsPath, relativePath);

        public string GetConfigPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseConfigPath : Path.Combine(_baseConfigPath, relativePath);

        public string GetLogsPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseLogsPath : Path.Combine(_baseLogsPath, relativePath);

        public string GetTempPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseTempPath : Path.Combine(_baseTempPath, relativePath);

        public string GetPluginsPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _basePluginsPath : Path.Combine(_basePluginsPath, relativePath);

        public string GetApplicationDataPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseAppDataPath : Path.Combine(_baseAppDataPath, relativePath);

        public string GetUserDocumentsPath(string relativePath = "") 
            => string.IsNullOrEmpty(relativePath) ? _baseUserDocsPath : Path.Combine(_baseUserDocsPath, relativePath);
    }
}

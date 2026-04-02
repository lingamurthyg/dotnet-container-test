// Platform Abstraction Service for Path Resolution
// Addresses containerization blockers: cz-dotnet-0001, cz-dotnet-0004, cz-dotnet-0045
using System;

namespace SyntheticLegacyCZDotNetApp.Services
{
    /// <summary>
    /// Abstracts platform-specific path resolution for cross-platform containerization.
    /// Implementations resolve paths based on environment variables for container deployments.
    /// </summary>
    public interface IPathResolver
    {
        string GetDataPath(string relativePath = "");
        string GetBackupPath(string relativePath = "");
        string GetArchivePath(string relativePath = "");
        string GetReportsPath(string relativePath = "");
        string GetConfigPath(string relativePath = "");
        string GetLogsPath(string relativePath = "");
        string GetTempPath(string relativePath = "");
        string GetPluginsPath(string relativePath = "");
        string GetApplicationDataPath(string relativePath = "");
        string GetUserDocumentsPath(string relativePath = "");
    }
}

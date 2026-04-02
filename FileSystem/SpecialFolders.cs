// RULE: cz-dotnet-0004 | Special Folders - FIXED
// RULE: cz-dotnet-0045 | User Profile Dependencies - FIXED
// BLOCKER: blocker-25 - Replaced special folders with application-owned directories
using System;
using System.IO;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class SpecialFolders
    {
        private readonly IPathResolver _pathResolver;

        // FIXED: Inject IPathResolver for application-owned directories
        public SpecialFolders(IPathResolver pathResolver)
        {
            _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        }

        // FIXED: Use application data path instead of Windows %APPDATA%
        public string GetAppData()
        {
            return _pathResolver.GetApplicationDataPath();
        }

        // FIXED: Use application install path instead of Program Files
        public string GetProgramFiles()
        {
            return Environment.GetEnvironmentVariable("APP_INSTALL_PATH") ?? "/app";
        }

        // FIXED: No desktop in containers - use application data path
        public string GetDesktop()
        {
            return _pathResolver.GetApplicationDataPath("desktop");
        }

        // FIXED: Use temp path instead of System32
        public string GetSystem32()
        {
            return _pathResolver.GetTempPath();
        }

        // FIXED: Use application data path for common data
        public string GetCommonData()
        {
            return _pathResolver.GetApplicationDataPath("common");
        }

        // FIXED: Use application-owned directory for file storage
        public void SaveToProfile(string file, byte[] data)
        {
            var filePath = _pathResolver.GetApplicationDataPath(file);
            File.WriteAllBytes(filePath, data);
        }
    }
}

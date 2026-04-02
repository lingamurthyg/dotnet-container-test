// RULE: cz-dotnet-0001 | Windows-Specific Paths - FIXED
// BLOCKER: blocker-3 - Replaced hardcoded Windows paths with IPathResolver service
using System;
using System.IO;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class WindowsSpecificPaths
    {
        private readonly IPathResolver _pathResolver;

        // FIXED: Inject IPathResolver for cross-platform path resolution
        public WindowsSpecificPaths(IPathResolver pathResolver)
        {
            _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        }

        // FIXED: Use path resolver for saving reports
        public void Save(string fileName, byte[] data)
        {
            var reportPath = _pathResolver.GetReportsPath(fileName);
            File.WriteAllBytes(reportPath, data);
        }

        // FIXED: Use path resolver for temp path
        public string GetTemp()
        {
            return _pathResolver.GetTempPath();
        }

        // FIXED: Use path resolver for archive operation
        public void Archive()
        {
            var currentDataPath = _pathResolver.GetDataPath("cur.dat");
            var archivePath = _pathResolver.GetArchivePath("data.bak");
            
            if (File.Exists(currentDataPath))
            {
                File.Move(currentDataPath, archivePath);
            }
        }

        // FIXED: Use path resolver for log path
        public string LogPath(string fileName)
        {
            return _pathResolver.GetLogsPath(fileName);
        }
    }
}

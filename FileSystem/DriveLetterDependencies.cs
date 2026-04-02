// RULE: cz-dotnet-0006 | Drive Letter Dependencies - FIXED
// BLOCKER: blocker-1 - Replaced hardcoded Windows paths with IPathResolver service
using System;
using System.IO;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class DriveLetterDependencies
    {
        private readonly IPathResolver _pathResolver;

        // FIXED: Inject IPathResolver instead of hardcoded drive letters
        public DriveLetterDependencies(IPathResolver pathResolver)
        {
            _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        }

        // FIXED: Use path resolver for data path
        public string GetDataPath(string file)
        {
            return _pathResolver.GetDataPath(file);
        }

        // FIXED: Use path resolver for archive path
        public string GetArchivePath(string file)
        {
            return _pathResolver.GetArchivePath(file);
        }

        // FIXED: Removed drive enumeration - not needed in containers
        public void CheckDrives()
        {
            // Container environments have a single root filesystem
            // Log the application data path instead
            Console.WriteLine($"Application data path: {_pathResolver.GetDataPath()}");
            Console.WriteLine($"Archive path: {_pathResolver.GetArchivePath()}");
        }

        // FIXED: Check if data directory exists using path resolver
        public bool DataDriveAvailable()
        {
            var dataPath = _pathResolver.GetDataPath();
            return Directory.Exists(dataPath);
        }

        // FIXED: Create directories using path resolver
        public void EnsureDirectories()
        {
            var ordersPath = _pathResolver.GetDataPath("Orders");
            Directory.CreateDirectory(ordersPath);
        }
    }
}

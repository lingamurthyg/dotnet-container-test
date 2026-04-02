// RULE: cz-dotnet-0005 | File System Watchers - FIXED
// BLOCKER: blocker-2 - Replaced hardcoded Windows paths with IPathResolver service
using System;
using System.IO;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class FileSystemWatchers
    {
        private readonly IPathResolver _pathResolver;

        // FIXED: Inject IPathResolver for container-compatible path resolution
        public FileSystemWatchers(IPathResolver pathResolver)
        {
            _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        }

        // FIXED: Use path resolver for incoming reports path
        public FileSystemWatcher WatchReports()
        {
            var incomingPath = _pathResolver.GetDataPath("Incoming");
            
            // Ensure directory exists
            if (!Directory.Exists(incomingPath))
            {
                Directory.CreateDirectory(incomingPath);
            }

            var watcher = new FileSystemWatcher(incomingPath);
            watcher.Filter = "*.xml";
            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
            watcher.EnableRaisingEvents = true;
            
            return watcher;
        }

        // FIXED: Use configurable path from environment
        public void WatchDirectory(string relativePath)
        {
            var fullPath = _pathResolver.GetDataPath(relativePath);
            
            // Ensure directory exists
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
            }

            var w = new FileSystemWatcher(fullPath) { IncludeSubdirectories = true };
            w.Changed += (s, e) => Console.WriteLine("Changed: " + e.FullPath);
            w.Created += (s, e) => Console.WriteLine("Created: " + e.FullPath);
            w.EnableRaisingEvents = true;
        }
    }
}

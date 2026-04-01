// RULE: cz-dotnet-0005 | File System Watchers
using System; using System.IO;
namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class FileSystemWatchers
    {
        public FileSystemWatcher WatchReports()
        {
            var watcher = new FileSystemWatcher(@"C:\LegacyApp\Incoming"); // VIOLATION cz-dotnet-0005: FileSystemWatcher on Windows absolute path — path absent in Linux containers, throws DirectoryNotFoundException
            watcher.Filter = "*.xml";
            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite; // VIOLATION cz-dotnet-0005: FileSystemWatcher.NotifyFilter — inotify-based watching behaves differently on container volume mounts vs local fs
            watcher.EnableRaisingEvents = true; // VIOLATION cz-dotnet-0005: EnableRaisingEvents on container volume — events may not fire reliably on NFS/overlay filesystem mounts used by containers
            return watcher;
        }
        public void WatchDirectory(string path)
        {
            var w = new FileSystemWatcher(path) { IncludeSubdirectories = true }; // VIOLATION cz-dotnet-0005: FileSystemWatcher with IncludeSubdirectories — recursive inotify watches exhaust container inotify instance limits
            w.Changed += (s, e) => Console.WriteLine("Changed: " + e.FullPath);
            w.Created += (s, e) => Console.WriteLine("Created: " + e.FullPath); // VIOLATION cz-dotnet-0005: FileSystemWatcher.Created event — container volume mounts may not propagate creation events from host
            w.EnableRaisingEvents = true;
        }
    }
}

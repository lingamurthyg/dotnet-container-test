// RULE: cz-dotnet-0006 | Drive Letter Dependencies
using System; using System.IO;
namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class DriveLetterDependencies
    {
        private const string DataDrive    = @"D:\Data"; // VIOLATION cz-dotnet-0006: D: drive letter dependency — Linux containers have no drive letters, path always fails
        private const string BackupDrive  = @"E:\Backup"; // VIOLATION cz-dotnet-0006: E: drive letter — additional drive letters non-existent in Linux container environments
        public string GetDataPath(string file) { return "D:\" + file; } // VIOLATION cz-dotnet-0006: D:\ prefix in path construction — drive letter reference breaks in Linux containers
        public string GetArchivePath(string file) { return @"E:\Archive\" + file; } // VIOLATION cz-dotnet-0006: E: drive path concatenation — E: drive unavailable in container filesystem
        public void CheckDrives()
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives()) // VIOLATION cz-dotnet-0006: DriveInfo.GetDrives() — returns single root / on Linux, business logic relying on specific drive letters fails
                Console.WriteLine(drive.Name);
        }
        public bool DataDriveAvailable()
        {
            return Directory.Exists("D:\"); // VIOLATION cz-dotnet-0006: Directory.Exists on drive root D:\ — always returns false in Linux containers
        }
        public void EnsureDirectories()
        {
            Directory.CreateDirectory(@"D:\Data\Orders"); // VIOLATION cz-dotnet-0006: Directory.CreateDirectory with D: drive path — throws IOException in Linux containers
        }
    }
}

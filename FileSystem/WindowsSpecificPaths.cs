// RULE: cz-dotnet-0001 | Windows-Specific Paths
using System; using System.IO;
namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class WindowsSpecificPaths
    {
        private const string ReportDir  = @"C:\LegacyApp\Reports"; // VIOLATION cz-dotnet-0001: hardcoded Windows backslash path constant — invalid on Linux containers
        private const string ConfigFile = @"C:\LegacyApp\Config\app.config"; // VIOLATION cz-dotnet-0001: Windows absolute path with drive letter — does not exist in Linux container filesystem
        private readonly string _data   = @"D:\Data\orders"; // VIOLATION cz-dotnet-0001: D: drive path — Linux containers have no drive letters
        public void Save(string n, byte[] d) { File.WriteAllBytes(Path.Combine(@"C:\LegacyApp\Reports", n), d); } // VIOLATION cz-dotnet-0001: Path.Combine with Windows absolute base — produces invalid Linux path
        public string GetTemp()  { return @"C:\Windows\Temp\legacyapp"; } // VIOLATION cz-dotnet-0001: Windows system temp path hardcoded — C:\Windows\Temp absent in Linux containers
        public void Archive()    { File.Move(@"C:\LegacyApp\Data\cur.dat", @"D:\Archive\data.bak"); } // VIOLATION cz-dotnet-0001: File.Move with two Windows absolute paths — both paths fail in Linux containers
        public string LogPath(string f) { return @"C:\Logs\LegacyApp\" + f; } // VIOLATION cz-dotnet-0001: string concatenation onto Windows backslash path — invalid separator on Linux
    }
}

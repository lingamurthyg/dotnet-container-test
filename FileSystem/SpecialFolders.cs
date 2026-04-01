// RULE: cz-dotnet-0004 | Special Folders
using System; using System.IO;
namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class SpecialFolders
    {
        public string GetAppData()   { return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData); } // VIOLATION cz-dotnet-0004: SpecialFolder.ApplicationData — resolves to Windows %APPDATA% path, empty or absent in Linux containers
        public string GetProgramFiles() { return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles); } // VIOLATION cz-dotnet-0004: SpecialFolder.ProgramFiles — returns C:\Program Files in Windows, empty string on Linux containers
        public string GetDesktop()   { return Environment.GetFolderPath(Environment.SpecialFolder.Desktop); } // VIOLATION cz-dotnet-0004: SpecialFolder.Desktop — no desktop environment in containers, returns empty string on Linux
        public string GetSystem32()  { return Environment.GetFolderPath(Environment.SpecialFolder.System); } // VIOLATION cz-dotnet-0004: SpecialFolder.System — maps to C:\Windows\System32, does not exist in Linux containers
        public string GetCommonData() { return Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData); } // VIOLATION cz-dotnet-0004: SpecialFolder.CommonApplicationData — Windows-specific path, differs between OS and container environments
        public void SaveToProfile(string file, byte[] data)
        {
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile); // VIOLATION cz-dotnet-0004: SpecialFolder.UserProfile — user profile path not guaranteed in non-root container environments
            File.WriteAllBytes(Path.Combine(userProfile, file), data);
        }
    }
}

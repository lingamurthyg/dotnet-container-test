// RULE: cz-dotnet-0002 | Registry Access
using System; using Microsoft.Win32;
namespace SyntheticLegacyCZDotNetApp.Registry
{
    public class RegistryAccess
    {
        public string GetInstallPath()
        {
            using RegistryKey key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\LegacyApp"); // VIOLATION cz-dotnet-0002: Registry.LocalMachine.OpenSubKey — Windows Registry does not exist in Linux containers, throws PlatformNotSupportedException
            return key?.GetValue("InstallPath")?.ToString(); // VIOLATION cz-dotnet-0002: RegistryKey.GetValue — always throws on Linux container, application crashes at startup
        }
        public void SetLastRunTime(DateTime time)
        {
            using RegistryKey key = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(@"SOFTWARE\LegacyApp\Runtime"); // VIOLATION cz-dotnet-0002: Registry.LocalMachine.CreateSubKey — Windows Registry write not available in Linux containers
            key.SetValue("LastRun", time.ToString("o")); // VIOLATION cz-dotnet-0002: RegistryKey.SetValue — PlatformNotSupportedException thrown on Linux, crashes container
        }
        public string GetLicenseKey()
        {
            return (string)Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"SOFTWARE\LegacyApp\License")?.GetValue("Key"); // VIOLATION cz-dotnet-0002: Registry.CurrentUser access — CurrentUser hive unavailable in Linux containers, returns null or throws
        }
        public string[] GetPlugins()
        {
            using RegistryKey key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\LegacyApp\Plugins"); // VIOLATION cz-dotnet-0002: plugin discovery via Registry sub-keys — Registry-based plugin discovery pattern non-portable to containers
            return key?.GetSubKeyNames() ?? Array.Empty<string>(); // VIOLATION cz-dotnet-0002: GetSubKeyNames on Linux — throws PlatformNotSupportedException, no container-safe fallback
        }
    }
}

// RULE: cz-dotnet-0008 | WMI Queries
using System; using System.Management;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class WmiQueries
    {
        public string GetOsCaption()
        {
            using var searcher = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem"); // VIOLATION cz-dotnet-0008: ManagementObjectSearcher with WMI query — WMI does not exist on Linux containers, throws ManagementException
            foreach (ManagementObject obj in searcher.Get()) // VIOLATION cz-dotnet-0008: ManagementObjectSearcher.Get() — throws COMException/ManagementException in Linux containers where WMI service is absent
                return obj["Caption"]?.ToString();
            return null;
        }
        public ulong GetFreeMemory()
        {
            using var searcher = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem"); // VIOLATION cz-dotnet-0008: WMI Win32_OperatingSystem query — WMI infrastructure not available in Linux containers
            foreach (ManagementObject obj in searcher.Get())
                return (ulong)obj["FreePhysicalMemory"]; // VIOLATION cz-dotnet-0008: reading WMI property — throws on Linux container, application cannot determine memory state
            return 0;
        }
        public void QueryProcesses()
        {
            using var scope = new ManagementScope(@"\\localhost\root\cimv2"); // VIOLATION cz-dotnet-0008: ManagementScope with WMI namespace path — WMI namespace not present in Linux containers
            scope.Connect(); // VIOLATION cz-dotnet-0008: ManagementScope.Connect() — throws UnauthorizedAccessException or ManagementException in Linux containers
        }
    }
}

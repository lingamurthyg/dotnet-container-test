// RULE: cz-dotnet-0008 | WMI Queries - FIXED
// BLOCKER: blocker-17 - Replaced WMI with cross-platform system information APIs
using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class WmiQueries
    {
        private readonly ILogger<WmiQueries> _logger;

        public WmiQueries(ILogger<WmiQueries> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use cross-platform RuntimeInformation
        public string GetOsCaption()
        {
            var osDescription = RuntimeInformation.OSDescription;
            _logger.LogInformation("OS: {OS}", osDescription);
            return osDescription;
        }

        // FIXED: Use cross-platform GC.GetGCMemoryInfo() or /proc/meminfo on Linux
        public ulong GetFreeMemory()
        {
            try
            {
                // For production: Read from /proc/meminfo on Linux or use GC.GetGCMemoryInfo()
                var gcInfo = GC.GetGCMemoryInfo();
                var totalMemory = gcInfo.TotalAvailableMemoryBytes;
                var usedMemory = GC.GetTotalMemory(false);
                var freeMemory = totalMemory - usedMemory;
                
                _logger.LogInformation("Free memory: {FreeMemory} bytes", freeMemory);
                return (ulong)freeMemory;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get free memory");
                return 0;
            }
        }

        // FIXED: Use cross-platform Process API
        public async Task QueryProcessesAsync()
        {
            try
            {
                var processes = Process.GetProcesses();
                _logger.LogInformation("Found {Count} processes", processes.Length);
                
                foreach (var process in processes)
                {
                    try
                    {
                        _logger.LogDebug("Process: {Name} (PID: {Id})", process.ProcessName, process.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to get process info for PID {Id}", process.Id);
                    }
                    finally
                    {
                        process.Dispose();
                    }
                }
                
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to query processes");
            }
        }

        // Synchronous wrapper for backward compatibility
        public void QueryProcesses()
        {
            QueryProcessesAsync().GetAwaiter().GetResult();
        }

        // FIXED: Get system metrics using cross-platform APIs
        public SystemMetrics GetSystemMetrics()
        {
            return new SystemMetrics
            {
                OsDescription = RuntimeInformation.OSDescription,
                Architecture = RuntimeInformation.OSArchitecture.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
                MachineName = Environment.MachineName,
                UserName = Environment.UserName
            };
        }
    }

    public class SystemMetrics
    {
        public string OsDescription { get; set; } = string.Empty;
        public string Architecture { get; set; } = string.Empty;
        public int ProcessorCount { get; set; }
        public bool Is64BitOperatingSystem { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }
}

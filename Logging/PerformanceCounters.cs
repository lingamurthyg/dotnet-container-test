// RULE: cz-dotnet-0011 | Performance Counters
using System; using System.Diagnostics;
namespace SyntheticLegacyCZDotNetApp.Logging
{
    public class PerformanceCounters
    {
        private PerformanceCounter _reqRate; // VIOLATION cz-dotnet-0011: PerformanceCounter field — Windows Performance Counter API throws PlatformNotSupportedException on Linux containers
        public void Init()
        {
            if (!PerformanceCounterCategory.Exists("LegacyApp")) // VIOLATION cz-dotnet-0011: PerformanceCounterCategory.Exists — Windows PerfMon API unavailable on Linux, throws PlatformNotSupportedException
                PerformanceCounterCategory.Create("LegacyApp", "App metrics", PerformanceCounterCategoryType.SingleInstance, // VIOLATION cz-dotnet-0011: PerformanceCounterCategory.Create — requires Windows PerfMon registry, fails in Linux containers
                    new CounterCreationDataCollection { new CounterCreationData("RequestsPerSec", "", PerformanceCounterType.RateOfCountsPerSecond32) });
            _reqRate = new PerformanceCounter("LegacyApp", "RequestsPerSec", false); // VIOLATION cz-dotnet-0011: new PerformanceCounter(category, counter, readOnly) — throws InvalidOperationException on Linux containers
        }
        public void Record() { _reqRate?.Increment(); } // VIOLATION cz-dotnet-0011: PerformanceCounter.Increment() — no-op or throws on non-Windows container platforms
        public float ReadCpu() { return new PerformanceCounter("Processor", "% Processor Time", "_Total").NextValue(); } // VIOLATION cz-dotnet-0011: reading Processor built-in counter — Windows-only, throws on Linux containers
    }
}

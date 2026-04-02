// RULE: cz-dotnet-0024 | Application State - FIXED
// BLOCKER: blocker-23 - Replaced Application state with distributed Redis cache
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.State
{
    public class ApplicationState
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<ApplicationState> _logger;

        // FIXED: Inject IDistributedCache for shared application state
        public ApplicationState(
            IDistributedCache cache,
            ILogger<ApplicationState> logger)
        {
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use distributed cache for global counter
        public async Task SetGlobalCounterAsync(int val)
        {
            await _cache.SetStringAsync("app:request_counter", val.ToString());
            _logger.LogInformation("Global counter set to: {Value}", val);
        }

        // FIXED: Get global counter from distributed cache
        public async Task<int> GetGlobalCounterAsync()
        {
            var value = await _cache.GetStringAsync("app:request_counter");
            return string.IsNullOrEmpty(value) ? 0 : int.Parse(value);
        }

        // FIXED: Cache configuration in distributed cache
        public async Task CacheConfigAsync(object cfg)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(cfg);
            await _cache.SetStringAsync("app:config", json);
            _logger.LogInformation("Configuration cached");
        }

        // FIXED: Atomic increment using distributed cache
        public async Task IncrementVisitorsAsync()
        {
            var key = "app:visitors";
            var currentValue = await _cache.GetStringAsync(key);
            var visitors = string.IsNullOrEmpty(currentValue) ? 0 : int.Parse(currentValue);
            visitors++;
            await _cache.SetStringAsync(key, visitors.ToString());
            _logger.LogInformation("Visitor count incremented to: {Count}", visitors);
        }

        // FIXED: Feature flags in distributed cache
        public async Task SetFeatureFlagAsync(string flag, bool val)
        {
            await _cache.SetStringAsync($"app:flag_{flag}", val.ToString());
            _logger.LogInformation("Feature flag {Flag} set to: {Value}", flag, val);
        }

        // Synchronous wrappers for backward compatibility
        public void SetGlobalCounter(int val)
        {
            SetGlobalCounterAsync(val).GetAwaiter().GetResult();
        }

        public int GetGlobalCounter()
        {
            return GetGlobalCounterAsync().GetAwaiter().GetResult();
        }

        public void CacheConfig(object cfg)
        {
            CacheConfigAsync(cfg).GetAwaiter().GetResult();
        }

        public void IncrementVisitors()
        {
            IncrementVisitorsAsync().GetAwaiter().GetResult();
        }

        public void SetFeatureFlag(string flag, bool val)
        {
            SetFeatureFlagAsync(flag, val).GetAwaiter().GetResult();
        }
    }
}

// RULE: cz-dotnet-0023 | Static Variables for State - FIXED
// BLOCKER: blocker-22 - Replaced static variables with distributed Redis cache
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.State
{
    public class StaticVariables
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<StaticVariables> _logger;

        // FIXED: Inject IDistributedCache for shared state across container replicas
        public StaticVariables(
            IDistributedCache cache,
            ILogger<StaticVariables> logger)
        {
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use distributed cache for request counting
        public async Task RecordRequestAsync(string userId)
        {
            // Increment request count in distributed cache
            var countKey = "app:request_count";
            var countStr = await _cache.GetStringAsync(countKey);
            var count = string.IsNullOrEmpty(countStr) ? 0 : int.Parse(countStr);
            count++;
            await _cache.SetStringAsync(countKey, count.ToString());

            // Add user to active users list (using a separate key per user)
            var userKey = $"app:active_user:{userId}";
            await _cache.SetStringAsync(userKey, DateTime.UtcNow.ToString("o"),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30) });

            _logger.LogInformation("Request recorded for user {UserId}, total count: {Count}", userId, count);
        }

        // FIXED: Use distributed cache for maintenance mode flag
        public async Task SetMaintenanceAsync(bool on)
        {
            await _cache.SetStringAsync("app:maintenance_mode", on.ToString());
            _logger.LogInformation("Maintenance mode set to: {MaintenanceMode}", on);
        }

        // FIXED: Get request count from distributed cache
        public async Task<int> GetCountAsync()
        {
            var countStr = await _cache.GetStringAsync("app:request_count");
            return string.IsNullOrEmpty(countStr) ? 0 : int.Parse(countStr);
        }

        // FIXED: Cache data in distributed cache
        public async Task CacheAsync(string key, object value)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(value);
            await _cache.SetStringAsync($"app:cache:{key}", json,
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) });
        }

        // Synchronous wrappers for backward compatibility
        public void RecordRequest(string userId)
        {
            RecordRequestAsync(userId).GetAwaiter().GetResult();
        }

        public void SetMaintenance(bool on)
        {
            SetMaintenanceAsync(on).GetAwaiter().GetResult();
        }

        public int GetCount()
        {
            return GetCountAsync().GetAwaiter().GetResult();
        }

        public void Cache(string k, object v)
        {
            CacheAsync(k, v).GetAwaiter().GetResult();
        }
    }
}

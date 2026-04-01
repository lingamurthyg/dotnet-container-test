// RULE: cz-dotnet-0025 | Local Memory Cache  (also covers 0026 ThreadStatic)
using System; using System.Runtime.Caching; using System.Threading;
namespace SyntheticLegacyCZDotNetApp.State
{
    public class LocalMemoryCache
    {
        private static readonly MemoryCache _cache = MemoryCache.Default; // VIOLATION cz-dotnet-0025: MemoryCache.Default without distributed backing — in-memory cache not shared across container replicas, stale data guaranteed
        public void Set(string k, object v) { _cache.Set(k, v, DateTimeOffset.MaxValue); } // VIOLATION cz-dotnet-0025: MemoryCache.Set without distributed store — cached data only available on this pod, cache misses on other replicas
        public object Get(string k)         { return _cache.Get(k); } // VIOLATION cz-dotnet-0025: MemoryCache.Get — returns null for items cached on other container pods
        public void Invalidate(string k)    { _cache.Remove(k); } // VIOLATION cz-dotnet-0025: MemoryCache.Remove — removes only from this pod's cache, other pods still serve stale data
        public bool Exists(string k)        { return _cache.Contains(k); } // VIOLATION cz-dotnet-0025: MemoryCache.Contains — only checks local cache, misses entries cached on sibling pods
        [ThreadStatic] private static string _currentUserId; // VIOLATION cz-dotnet-0026: [ThreadStatic] field — thread-local storage causes stale user context when ASP.NET thread pool reuses threads across requests in containers
        [ThreadStatic] private static string _tenantId; // VIOLATION cz-dotnet-0026: second [ThreadStatic] field — tenant context leaks between requests when container thread pool recycles threads
        public static void SetUser(string u)   { _currentUserId = u; } // VIOLATION cz-dotnet-0026: writing to [ThreadStatic] field — thread may be reused for different request in container, leaking context
        public static string GetUser()         { return _currentUserId; } // VIOLATION cz-dotnet-0026: reading [ThreadStatic] field — may return previous request's user ID when thread is recycled in container thread pool
        public static void SetTenant(string t) { _tenantId = t; } // VIOLATION cz-dotnet-0026: mutating [ThreadStatic] tenant — stale tenant ID if not cleared after request completes in container
    }
}

// RULE: cz-dotnet-0023 | Static Variables for State
using System; using System.Collections.Generic; using System.Collections.Concurrent;
namespace SyntheticLegacyCZDotNetApp.State
{
    public class StaticVariables
    {
        private static int _requestCount = 0; // VIOLATION cz-dotnet-0023: static int field for request count — per-pod counter, inaccurate in multi-replica container deployment
        private static readonly Dictionary<string, object> _cache = new(); // VIOLATION cz-dotnet-0023: static Dictionary for cache — per-JVM/CLR heap, not shared between container replicas
        private static readonly List<string> _activeUsers = new(); // VIOLATION cz-dotnet-0023: static List for active users — each container pod maintains independent list, cluster total is inaccurate
        private static bool _maintenanceMode = false; // VIOLATION cz-dotnet-0023: static bool flag — setting maintenance mode on one pod leaves other pods serving traffic
        private static string _currentEnv = "unknown"; // VIOLATION cz-dotnet-0023: static mutable string — environment override on one pod not propagated to container siblings
        public static void RecordRequest(string userId) { _requestCount++; _activeUsers.Add(userId); } // VIOLATION cz-dotnet-0023: mutating static counter and list — increments only on this container's CLR instance
        public static void SetMaintenance(bool on) { _maintenanceMode = on; } // VIOLATION cz-dotnet-0023: mutating static maintenance flag — flag change not propagated to other container pods
        public static int GetCount() { return _requestCount; } // VIOLATION cz-dotnet-0023: returning static counter — reports only this container's count, misleading in horizontally scaled deployment
        public static void Cache(string k, object v) { _cache[k] = v; } // VIOLATION cz-dotnet-0023: writing to static dictionary cache — cache entries not shared across container replicas
    }
}

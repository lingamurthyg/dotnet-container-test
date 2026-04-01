// RULE: cz-dotnet-0024 | Application State
using System; using System.Web;
namespace SyntheticLegacyCZDotNetApp.State
{
    public class ApplicationState
    {
        public void SetGlobalCounter(HttpApplication app, int val) { app.Application["RequestCounter"] = val; } // VIOLATION cz-dotnet-0024: HttpApplication.Application state write — ASP.NET Application state is per-process, not shared across container instances
        public int GetGlobalCounter(HttpApplication app) { return (int)(app.Application["RequestCounter"] ?? 0); } // VIOLATION cz-dotnet-0024: reading from Application state — value only accurate for this single container pod
        public void CacheConfig(HttpApplication app, object cfg) { app.Application["Config"] = cfg; } // VIOLATION cz-dotnet-0024: caching config in Application state — config changes on one pod not visible to other container replicas
        public void IncrementVisitors(HttpApplicationState state)
        {
            state.Lock(); // VIOLATION cz-dotnet-0024: HttpApplicationState.Lock — locking is per-process, provides no cross-container atomicity
            state["Visitors"] = (int)(state["Visitors"] ?? 0) + 1; // VIOLATION cz-dotnet-0024: incrementing visitor counter in Application state — counter isolated to single container pod
            state.UnLock();
        }
        public void SetFeatureFlag(HttpApplication app, string flag, bool val) { app.Application["flag_" + flag] = val; } // VIOLATION cz-dotnet-0024: feature flag in Application state — flag set on one container not propagated to other pods in cluster
    }
}

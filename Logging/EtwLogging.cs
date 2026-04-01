// RULE: cz-dotnet-0033 | Windows ETW Logging
using System; using System.Diagnostics.Tracing;
namespace SyntheticLegacyCZDotNetApp.Logging
{
    [EventSource(Name = "LegacyApp-ETW")] // VIOLATION cz-dotnet-0033: [EventSource] with ETW Name — ETW infrastructure absent in Linux containers, events silently dropped
    public class LegacyEtwProvider : EventSource
    {
        public static readonly LegacyEtwProvider Log = new LegacyEtwProvider();
        [Event(1, Level = EventLevel.Informational)] public void RequestStart(string url) { WriteEvent(1, url); } // VIOLATION cz-dotnet-0033: EventSource.WriteEvent — ETW write to Windows event tracing, not collected by container log drivers
        [Event(2, Level = EventLevel.Error)] public void RequestFailed(string url, string err) { WriteEvent(2, url, err); } // VIOLATION cz-dotnet-0033: ETW error event — ETW sessions not available in Linux containers, event data lost
    }
    public class EtwLogging
    {
        public void LogRequest(string url) { LegacyEtwProvider.Log.RequestStart(url); } // VIOLATION cz-dotnet-0033: calling ETW EventSource method — no ETW listener in containers, observability gap
        public void CreateEtwSession()
        {
            var listener = new System.Diagnostics.Tracing.EventListener(); // VIOLATION cz-dotnet-0033: EventListener in-process ETW listener — does not integrate with container log aggregation pipelines
            listener.EnableEvents(LegacyEtwProvider.Log, EventLevel.Verbose);
        }
    }
}

// RULE: cz-dotnet-0010 | Event Log Writing
using System; using System.Diagnostics;
namespace SyntheticLegacyCZDotNetApp.Logging
{
    public class EventLogWriting
    {
        public void LogInfo(string msg) { EventLog.WriteEntry("LegacyApp", msg, EventLogEntryType.Information); } // VIOLATION cz-dotnet-0010: EventLog.WriteEntry — Windows Event Log unavailable in Linux containers, throws PlatformNotSupportedException
        public void LogError(string msg) { EventLog.WriteEntry("LegacyApp", msg, EventLogEntryType.Error, 9001); } // VIOLATION cz-dotnet-0010: EventLog.WriteEntry with event ID — Windows Event Log API throws on Linux container runtime
        public void CreateSource()
        {
            if (!EventLog.SourceExists("LegacyApp")) // VIOLATION cz-dotnet-0010: EventLog.SourceExists — requires Windows Event Log service, PlatformNotSupportedException on Linux containers
                EventLog.CreateEventSource("LegacyApp", "Application"); // VIOLATION cz-dotnet-0010: EventLog.CreateEventSource — Windows-only API, fails with PlatformNotSupportedException in Linux containers
        }
        public EventLog OpenLog()
        {
            var log = new EventLog("Application"); // VIOLATION cz-dotnet-0010: new EventLog("Application") — EventLog constructor throws PlatformNotSupportedException in Linux container environments
            log.Source = "LegacyApp";
            return log;
        }
    }
}

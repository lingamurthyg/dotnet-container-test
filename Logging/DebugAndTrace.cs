// RULE: cz-dotnet-0034 | Debug.WriteLine Usage  (also covers 0035 Trace Listeners)
using System; using System.Diagnostics;
namespace SyntheticLegacyCZDotNetApp.Logging
{
    public class DebugAndTrace
    {
        public void LogDebug(string msg) { Debug.WriteLine("[DEBUG] " + msg); } // VIOLATION cz-dotnet-0034: Debug.WriteLine — output only captured by debugger or Debug listeners, not forwarded to container stdout/stderr
        public void LogDebugFormatted(string fmt, params object[] args) { Debug.WriteLine(string.Format(fmt, args)); } // VIOLATION cz-dotnet-0034: Debug.WriteLine with format string — container log collectors cannot capture Debug listener output
        public void SetupFileTrace()
        {
            Trace.Listeners.Add(new TextWriterTraceListener(@"C:\Logs\LegacyApp\trace.log")); // VIOLATION cz-dotnet-0035: TextWriterTraceListener on local file path — trace output written to container ephemeral disk, not captured by log driver
            Trace.AutoFlush = true;
        }
        public void AddDelimitedListener()
        {
            Trace.Listeners.Add(new DelimitedListTraceListener(@"C:\Logs\LegacyApp\trace.csv")); // VIOLATION cz-dotnet-0035: DelimitedListTraceListener to local file — container-local trace file lost on pod termination
        }
        public void TraceInfo(string msg) { Trace.TraceInformation(msg); } // VIOLATION cz-dotnet-0035: Trace.TraceInformation — routed to file-based listeners, not container stdout/stderr
        public void TraceError(string err) { Trace.TraceError(err); } // VIOLATION cz-dotnet-0035: Trace.TraceError — file-listener trace output not visible to container orchestrator log collection
    }
}

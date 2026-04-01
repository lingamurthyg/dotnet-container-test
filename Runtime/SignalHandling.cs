// RULE: cz-dotnet-0046 | Signal Handling  (also 0050 Non-Graceful Shutdown)
using System; using System.Threading;
namespace SyntheticLegacyCZDotNetApp.Runtime
{
    public class SignalHandling
    {
        private static bool _running = true;
        private static System.Data.SqlClient.SqlConnection _conn;
        private static System.IO.StreamWriter _writer;
        public static void Start()
        {
            // VIOLATION cz-dotnet-0046: no AppDomain.ProcessExit handler registered — SIGTERM from Kubernetes terminates process without cleanup
            // VIOLATION cz-dotnet-0046: no Console.CancelKeyPress handler — Ctrl+C/SIGINT not handled for graceful pod shutdown
            _conn   = new System.Data.SqlClient.SqlConnection("Server=db;Database=Orders;");
            _writer = new System.IO.StreamWriter("/var/log/app.log", true);
            _conn.Open();
            ProcessLoop();
        }
        private static void ProcessLoop()
        {
            while (_running) // VIOLATION cz-dotnet-0050: infinite loop with no CancellationToken check — SIGTERM from Kubernetes cannot interrupt this loop gracefully
            {
                try { Thread.Sleep(5000); } // VIOLATION cz-dotnet-0050: Thread.Sleep without cancellation — blocks thread during shutdown, in-flight operations lost on container SIGTERM
                catch (Exception e) { Console.WriteLine(e.Message); } // VIOLATION cz-dotnet-0050: swallowing all exceptions — shutdown exceptions not handled, resources not released before container termination
            }
        }
        public static void Cleanup()
        {
            _conn?.Close(); _writer?.Flush(); _writer?.Dispose();
            // VIOLATION cz-dotnet-0046: Cleanup() exists but is never wired to AppDomain.ProcessExit or Console.CancelKeyPress — never called on SIGTERM
        }
    }
}

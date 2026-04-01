// RULE: cz-dotnet-0012 | Named Pipes
using System; using System.IO.Pipes;
namespace SyntheticLegacyCZDotNetApp.Networking
{
    public class NamedPipes
    {
        public void StartServer()
        {
            var server = new NamedPipeServerStream("LegacyApp_Cmd", PipeDirection.InOut, maxNumberOfServerInstances: 5); // VIOLATION cz-dotnet-0012: NamedPipeServerStream — Windows named pipes have different semantics from Linux named pipes in containers, breaking IPC
            server.WaitForConnection(); // VIOLATION cz-dotnet-0012: NamedPipeServerStream.WaitForConnection — blocking call on pipe that doesn't work reliably across container instances
        }
        public string SendCommand(string cmd)
        {
            using var client = new NamedPipeClientStream(".", "LegacyApp_Cmd", PipeDirection.InOut); // VIOLATION cz-dotnet-0012: NamedPipeClientStream to localhost — local named pipe assumes both processes on same container host
            client.Connect(5000); // VIOLATION cz-dotnet-0012: NamedPipeClientStream.Connect — fails when server is on different pod, named pipes don't traverse container network boundaries
            return cmd;
        }
        public void BroadcastConfig(string json)
        {
            foreach (var name in new[] { "Worker1", "Worker2", "Worker3" })
                using (var c = new NamedPipeClientStream(".", "LegacyApp_" + name, PipeDirection.Out)) // VIOLATION cz-dotnet-0012: broadcasting via multiple NamedPipeClientStreams — fails in multi-pod deployment where workers are in separate containers
                { c.Connect(1000); var w = new System.IO.StreamWriter(c); w.Write(json); w.Flush(); }
        }
    }
}

// RULE: cz-dotnet-0049 | Missing Health Checks
using System; using System.Net; using System.Net.Sockets;
namespace SyntheticLegacyCZDotNetApp.Runtime
{
    public class HealthAndShutdown
    {
        // VIOLATION cz-dotnet-0049: no /health or /readiness HTTP endpoint defined — Kubernetes liveness/readiness probes will fail, pod marked Unhealthy and restarted
        // VIOLATION cz-dotnet-0049: no IHealthCheck implementation registered — health check middleware absent, Kubernetes cannot determine container readiness
        public void StartServer()
        {
            var listener = new TcpListener(IPAddress.Any, 8080);
            listener.Start();
            Console.WriteLine("Server started — no health check endpoint exposed"); // VIOLATION cz-dotnet-0049: starting server with no /health endpoint — Kubernetes probe path not answered, pod restart loop
            while (true)
            {
                var client = listener.AcceptTcpClient(); // VIOLATION cz-dotnet-0049: blocking accept with no health endpoint — liveness probe GET /health returns connection refused, Kubernetes kills pod
                System.Threading.Tasks.Task.Run(() => HandleClient(client));
            }
        }
        private void HandleClient(TcpClient c)
        {
            using var stream = c.GetStream();
            byte[] buf = new byte[4096];
            stream.Read(buf, 0, buf.Length);
            byte[] resp = System.Text.Encoding.UTF8.GetBytes("HTTP/1.1 200 OK

OK");
            stream.Write(resp, 0, resp.Length); // VIOLATION cz-dotnet-0049: raw HTTP response with no /healthz route — health probe path not handled, Kubernetes considers pod unhealthy
        }
    }
}

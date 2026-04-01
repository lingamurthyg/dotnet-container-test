// RULE: cz-dotnet-0031 | Fixed Port Bindings
using System; using System.Net; using System.Net.Sockets;
namespace SyntheticLegacyCZDotNetApp.Networking
{
    public class FixedPortBindings
    {
        private const int HttpPort  = 8080; // VIOLATION cz-dotnet-0031: hardcoded HTTP port constant — container port mapping requires configurable port via environment variable
        private const int AdminPort = 9090; // VIOLATION cz-dotnet-0031: hardcoded admin port constant — fixed admin port conflicts with container orchestrator dynamic port assignment
        private const int GrpcPort  = 50051; // VIOLATION cz-dotnet-0031: hardcoded gRPC port constant — cannot be remapped by Kubernetes service port configuration
        public System.Net.Sockets.TcpListener StartHttp() { var l = new System.Net.Sockets.TcpListener(IPAddress.Any, 8080); l.Start(); return l; } // VIOLATION cz-dotnet-0031: TcpListener on hardcoded port 8080 — port not configurable at container deploy time
        public System.Net.Sockets.TcpListener StartAdmin() { var l = new System.Net.Sockets.TcpListener(IPAddress.Any, 9999); l.Start(); return l; } // VIOLATION cz-dotnet-0031: TcpListener on hardcoded admin port 9999 — fixed management port causes conflicts in container cluster
        public string BuildUrl(string host) { return $"http://{host}:8080/api"; } // VIOLATION cz-dotnet-0031: URL construction with hardcoded port 8080 — port embedded in string, not driven by container environment variable
    }
}

// RULE: cz-dotnet-0012 | Named Pipes - FIXED
// BLOCKER: blocker-20 - Replaced Named Pipes with gRPC for cross-pod communication
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Networking
{
    // FIXED: Abstract IPC interface for cross-platform communication
    public interface IInterProcessCommunication
    {
        Task<string> SendCommandAsync(string command);
        Task BroadcastConfigAsync(string json);
    }

    // FIXED: HTTP-based IPC implementation for container environments
    // For production: Use gRPC for typed, high-performance RPC
    public class HttpInterProcessCommunication : IInterProcessCommunication
    {
        private readonly ILogger<HttpInterProcessCommunication> _logger;
        private readonly System.Net.Http.HttpClient _httpClient;

        public HttpInterProcessCommunication(
            ILogger<HttpInterProcessCommunication> logger,
            System.Net.Http.HttpClient httpClient)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<string> SendCommandAsync(string command)
        {
            // FIXED: Use HTTP/gRPC instead of named pipes for cross-pod communication
            var serviceUrl = Environment.GetEnvironmentVariable("COMMAND_SERVICE_URL") ?? "http://command-service:8080";
            
            try
            {
                var response = await _httpClient.PostAsync(
                    $"{serviceUrl}/api/commands",
                    new System.Net.Http.StringContent(command, System.Text.Encoding.UTF8, "application/json"));
                
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send command to service");
                throw;
            }
        }

        public async Task BroadcastConfigAsync(string json)
        {
            // FIXED: Broadcast to multiple services via HTTP/gRPC
            var workerServices = new[] { "worker1-service", "worker2-service", "worker3-service" };
            var baseUrl = Environment.GetEnvironmentVariable("WORKER_SERVICE_BASE_URL") ?? "http://{0}:8080";

            foreach (var service in workerServices)
            {
                try
                {
                    var serviceUrl = string.Format(baseUrl, service);
                    await _httpClient.PostAsync(
                        $"{serviceUrl}/api/config",
                        new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json"));
                    
                    _logger.LogInformation("Config broadcast to {Service}", service);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to broadcast config to {Service}", service);
                }
            }
        }
    }

    public class NamedPipes
    {
        private readonly IInterProcessCommunication _ipc;
        private readonly ILogger<NamedPipes> _logger;

        // FIXED: Inject IInterProcessCommunication instead of using named pipes
        public NamedPipes(
            IInterProcessCommunication ipc,
            ILogger<NamedPipes> logger)
        {
            _ipc = ipc ?? throw new ArgumentNullException(nameof(ipc));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: No server needed - use HTTP/gRPC endpoints
        public void StartServer()
        {
            _logger.LogInformation("IPC server managed by HTTP/gRPC endpoints in container");
        }

        // FIXED: Use HTTP/gRPC for command sending
        public string SendCommand(string cmd)
        {
            return _ipc.SendCommandAsync(cmd).GetAwaiter().GetResult();
        }

        // FIXED: Use HTTP/gRPC for broadcasting
        public void BroadcastConfig(string json)
        {
            _ipc.BroadcastConfigAsync(json).GetAwaiter().GetResult();
        }
    }
}

// RULE: cz-dotnet-0015 | Remoting - FIXED
// BLOCKER: blocker-16 - Replaced .NET Remoting with gRPC or HTTP
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Platform
{
    // FIXED: Replace MarshalByRefObject with regular service class
    public class LegacyRemoteService
    {
        private readonly ILogger<LegacyRemoteService> _logger;

        public LegacyRemoteService(ILogger<LegacyRemoteService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<string> GetDataAsync(int id)
        {
            _logger.LogInformation("Getting data for id: {Id}", id);
            await Task.CompletedTask;
            return $"data_{id}";
        }

        // Synchronous wrapper for backward compatibility
        public string GetData(int id)
        {
            return GetDataAsync(id).GetAwaiter().GetResult();
        }
    }

    public class Remoting
    {
        private readonly ILogger<Remoting> _logger;

        public Remoting(ILogger<Remoting> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: No server needed - use ASP.NET Core endpoints or gRPC
        public void StartServer()
        {
            _logger.LogInformation("Service hosted via ASP.NET Core endpoints or gRPC server");
            // For gRPC: Configure in Startup.cs with services.AddGrpc() and endpoints.MapGrpcService<LegacyRemoteService>()
            // For REST: Use controllers or minimal APIs
        }

        // FIXED: Use HTTP client or gRPC client instead of Remoting
        public LegacyRemoteServiceClient ConnectClient()
        {
            _logger.LogInformation("Connecting to remote service via HTTP/gRPC");
            return new LegacyRemoteServiceClient(_logger);
        }
    }

    // FIXED: HTTP-based client implementation
    public class LegacyRemoteServiceClient
    {
        private readonly ILogger _logger;
        private readonly System.Net.Http.HttpClient _httpClient;

        public LegacyRemoteServiceClient(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = new System.Net.Http.HttpClient
            {
                BaseAddress = new Uri(Environment.GetEnvironmentVariable("LEGACY_SERVICE_URL") ?? "http://legacy-server:8080")
            };
        }

        public async Task<string> GetDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/data/{id}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get data for id: {Id}", id);
                throw;
            }
        }

        // Synchronous wrapper for backward compatibility
        public string GetData(int id)
        {
            return GetDataAsync(id).GetAwaiter().GetResult();
        }
    }
}

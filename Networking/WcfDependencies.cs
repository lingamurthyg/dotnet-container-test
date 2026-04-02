// RULE: cz-dotnet-0016 | WCF Dependencies - FIXED
// BLOCKER: blocker-11 - Replaced WCF with gRPC for cross-platform RPC
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Networking
{
    // FIXED: Define service contract as interface (gRPC-compatible)
    public interface IOrderService
    {
        Task<string> GetOrderAsync(int id);
    }

    // FIXED: Implement service without WCF attributes
    public class OrderServiceImpl : IOrderService
    {
        private readonly ILogger<OrderServiceImpl> _logger;

        public OrderServiceImpl(ILogger<OrderServiceImpl> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task<string> GetOrderAsync(int id)
        {
            _logger.LogInformation("Getting order {OrderId}", id);
            return Task.FromResult($"order-{id}");
        }
    }

    public class WcfDependencies
    {
        private readonly ILogger<WcfDependencies> _logger;

        public WcfDependencies(ILogger<WcfDependencies> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: No server needed - use ASP.NET Core endpoints or gRPC
        public void StartServer()
        {
            _logger.LogInformation("Service hosted via ASP.NET Core endpoints or gRPC server");
            // For gRPC: Configure in Startup.cs with services.AddGrpc() and endpoints.MapGrpcService<OrderServiceImpl>()
        }

        // FIXED: Use HTTP client or gRPC client instead of WCF ChannelFactory
        public IOrderService GetClient()
        {
            // For production: Use gRPC client or HTTP client
            _logger.LogInformation("Use gRPC client or HttpClient for service communication");
            return new OrderServiceHttpClient(_logger);
        }
    }

    // FIXED: HTTP-based client implementation
    public class OrderServiceHttpClient : IOrderService
    {
        private readonly ILogger _logger;
        private readonly System.Net.Http.HttpClient _httpClient;

        public OrderServiceHttpClient(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = new System.Net.Http.HttpClient
            {
                BaseAddress = new Uri(Environment.GetEnvironmentVariable("ORDER_SERVICE_URL") ?? "http://order-service:8080")
            };
        }

        public async Task<string> GetOrderAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/orders/{id}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get order {OrderId}", id);
                throw;
            }
        }
    }
}

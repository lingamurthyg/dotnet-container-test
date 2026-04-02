// RULE: cz-dotnet-0009 | Windows Services - FIXED
// BLOCKER: blocker-9 - Migrated to .NET Generic Host with IHostedService
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.WindowsServices
{
    // FIXED: Replace ServiceBase with IHostedService for container deployment
    public class OrderProcessingService : IHostedService
    {
        private readonly ILogger<OrderProcessingService> _logger;
        private readonly IHostApplicationLifetime _lifetime;
        private Timer _timer;

        public OrderProcessingService(
            ILogger<OrderProcessingService> logger,
            IHostApplicationLifetime lifetime)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _lifetime = lifetime ?? throw new ArgumentNullException(nameof(lifetime));
        }

        // FIXED: Replace OnStart with StartAsync
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("OrderProcessingService starting...");
            
            // Start background processing
            _timer = new Timer(ProcessOrders, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            
            return Task.CompletedTask;
        }

        // FIXED: Replace OnStop with StopAsync
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("OrderProcessingService stopping...");
            
            _timer?.Change(Timeout.Infinite, 0);
            _timer?.Dispose();
            
            return Task.CompletedTask;
        }

        private void ProcessOrders(object state)
        {
            _logger.LogInformation("Processing orders...");
            // Order processing logic here
        }
    }

    // FIXED: Use Generic Host instead of ServiceBase.Run
    public class ServiceEntry
    {
        public static async Task Main(string[] args)
        {
            await Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddHostedService<OrderProcessingService>();
                })
                .Build()
                .RunAsync();
        }
    }
}

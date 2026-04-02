// ASP.NET Core Startup Configuration for Containerized Application
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SyntheticLegacyCZDotNetApp.Services;
using SyntheticLegacyCZDotNetApp.IIS;
using SyntheticLegacyCZDotNetApp.Networking;
using StackExchange.Redis;
using System;

namespace SyntheticLegacyCZDotNetApp
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // FIXED: Register path resolver service
            services.AddSingleton<IPathResolver, ContainerPathResolver>();

            // FIXED: Register configuration service
            services.AddSingleton<IConfigurationService, EnvironmentConfigurationService>();

            // FIXED: Register message queue service
            services.AddSingleton<IMessageQueue, InMemoryMessageQueue>();
            // For production: Use RabbitMQ, Azure Service Bus, or Amazon SQS
            // services.AddMassTransit(x => {
            //     x.UsingRabbitMq((context, cfg) => {
            //         cfg.Host(Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "rabbitmq");
            //     });
            // });

            // FIXED: Register IPC service
            services.AddHttpClient<IInterProcessCommunication, HttpInterProcessCommunication>();

            // FIXED: Configure distributed Redis cache
            var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION") 
                ?? "localhost:6379";
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "LegacyApp_";
            });

            // FIXED: Configure distributed session with Redis
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // FIXED: Configure Data Protection with Redis
            services.AddDataProtection()
                .PersistKeysToStackExchangeRedis(
                    StackExchange.Redis.ConnectionMultiplexer.Connect(redisConnection),
                    "DataProtection-Keys")
                .SetApplicationName("LegacyApp");

            // FIXED: Configure JWT authentication
            services.AddAuthentication("Bearer")
                .AddJwtBearer(options =>
                {
                    options.Authority = Environment.GetEnvironmentVariable("JWT_AUTHORITY");
                    options.Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
                });

            // FIXED: Add HTTP context accessor for session access
            services.AddHttpContextAccessor();

            // FIXED: Add hosted services
            services.AddHostedService<ApplicationStartupService>();

            // Add controllers and other services
            services.AddControllers();
            services.AddHealthChecks();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // FIXED: Use global exception middleware
            app.UseGlobalAsaxEquivalents();

            app.UseRouting();

            // FIXED: Use session middleware
            app.UseSession();

            // FIXED: Use authentication and authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // FIXED: Use custom middleware
            app.UseMiddleware<RequestAuditMiddleware>();
            app.UseMiddleware<LegacySecurityMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health");
                
                // FIXED: Map legacy routes
                endpoints.MapReportRoutes();
            });
        }
    }
}

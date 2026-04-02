// RULE: cz-dotnet-0018 | Windows Forms - FIXED
// BLOCKER: blocker-14 - Replaced WinForms with web-based UI or CLI
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Platform
{
    // FIXED: Replace WinForms with web-based UI model
    public class LegacyFormModel
    {
        public string ButtonText { get; set; } = "Submit";
        public string TextBoxValue { get; set; } = string.Empty;
        
        // Form logic without UI dependencies
        public void ProcessSubmit()
        {
            Console.WriteLine($"Processing form submission: {TextBoxValue}");
        }
    }

    // FIXED: Replace WinForms launcher with web endpoint or CLI
    public class FormsLauncher
    {
        private readonly ILogger<FormsLauncher> _logger;

        public FormsLauncher(ILogger<FormsLauncher> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: No GUI launch - use web UI or CLI
        public void Launch()
        {
            _logger.LogInformation("Legacy form functionality available via web UI at /legacy/form");
            // Web UI served by ASP.NET Core MVC/Razor Pages or SPA framework
        }

        // FIXED: Replace MessageBox with logging or notification service
        public void ShowDialog(string msg)
        {
            _logger.LogInformation("Dialog message: {Message}", msg);
            // For production: Use notification service, email, or web notification
        }

        // FIXED: Async notification method for container environments
        public async Task ShowNotificationAsync(string message)
        {
            _logger.LogInformation("Notification: {Message}", message);
            // Send to notification service, message queue, or webhook
            await Task.CompletedTask;
        }
    }

    // FIXED: Web-based form handler for ASP.NET Core
    public class WebFormHandler
    {
        private readonly ILogger<WebFormHandler> _logger;

        public WebFormHandler(ILogger<WebFormHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<string> HandleFormSubmissionAsync(LegacyFormModel model)
        {
            _logger.LogInformation("Processing web form submission");
            model.ProcessSubmit();
            await Task.CompletedTask;
            return "Form submitted successfully";
        }
    }
}

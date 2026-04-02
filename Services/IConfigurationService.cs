// Cloud-native Configuration Service Interface
// Replaces Windows Registry with environment variables and cloud configuration services
// Addresses blocker: cz-dotnet-0002
using System;
using System.Collections.Generic;

namespace SyntheticLegacyCZDotNetApp.Services
{
    /// <summary>
    /// Abstracts configuration storage for cross-platform containerization.
    /// Replaces Windows Registry with environment variables and cloud-native config services.
    /// </summary>
    public interface IConfigurationService
    {
        string GetInstallPath();
        void SetLastRunTime(DateTime time);
        DateTime? GetLastRunTime();
        string GetLicenseKey();
        string[] GetPlugins();
        string GetValue(string key, string defaultValue = null);
        void SetValue(string key, string value);
    }
}

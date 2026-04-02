// RULE: cz-dotnet-0002 | Registry Access - FIXED
// BLOCKER: blocker-7 - Replaced Windows Registry with IConfigurationService
using System;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.Registry
{
    public class RegistryAccess
    {
        private readonly IConfigurationService _configService;

        // FIXED: Inject IConfigurationService to replace Registry access
        public RegistryAccess(IConfigurationService configService)
        {
            _configService = configService ?? throw new ArgumentNullException(nameof(configService));
        }

        // FIXED: Use configuration service instead of Registry
        public string GetInstallPath()
        {
            return _configService.GetInstallPath();
        }

        // FIXED: Use configuration service for runtime state
        public void SetLastRunTime(DateTime time)
        {
            _configService.SetLastRunTime(time);
        }

        // FIXED: Use configuration service for license key
        public string GetLicenseKey()
        {
            return _configService.GetLicenseKey();
        }

        // FIXED: Use configuration service for plugin discovery
        public string[] GetPlugins()
        {
            return _configService.GetPlugins();
        }
    }
}

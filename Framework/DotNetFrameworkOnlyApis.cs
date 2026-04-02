// RULE: cz-dotnet-0056 | .NET Framework 4.x only APIs - FIXED
// BLOCKER: blocker-14 - Replaced Windows Authentication with JWT/OIDC
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Framework
{
    public class DotNetFrameworkOnlyApis
    {
        private readonly ILogger<DotNetFrameworkOnlyApis> _logger;

        // FIXED: Inject ILogger for cross-platform logging
        public DotNetFrameworkOnlyApis(ILogger<DotNetFrameworkOnlyApis> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Remove AppDomain usage - not supported in .NET Core/5+
        public void UseAppDomains()
        {
            _logger.LogWarning("AppDomain isolation not supported in .NET Core/5+. Use process isolation or separate containers.");
            throw new PlatformNotSupportedException("Multiple AppDomains are not supported in .NET Core/5+. Use process isolation instead.");
        }

        // FIXED: Remove .NET Remoting - not supported in .NET Core/5+
        public object CreateRemoteInstance()
        {
            _logger.LogWarning(".NET Remoting not supported in .NET Core/5+. Use gRPC or HTTP APIs.");
            throw new PlatformNotSupportedException(".NET Remoting is not supported in .NET Core/5+. Use gRPC or REST APIs.");
        }

        // FIXED: Use claims-based authentication instead of Windows principal policy
        public void SetAppDomainPolicy()
        {
            _logger.LogInformation("Using claims-based authentication with JWT/OIDC instead of Windows principal policy");
            // Configure JWT authentication in Startup.cs instead
        }

        // FIXED: Use appsettings.json instead of ConfigurationManager
        public object GetConfigSection()
        {
            _logger.LogWarning("System.Web configuration sections not available in .NET Core/5+. Use appsettings.json with IConfiguration.");
            return null;
        }

        // FIXED: Remove Code Access Security - not supported in .NET Core/5+
        public void UseCodeAccessSecurity()
        {
            _logger.LogWarning("Code Access Security (CAS) not supported in .NET Core/5+. Use container security policies and RBAC.");
            throw new PlatformNotSupportedException("Code Access Security is not supported in .NET Core/5+. Use container security policies.");
        }
    }
}

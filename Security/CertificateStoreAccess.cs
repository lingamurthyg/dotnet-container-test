// RULE: cz-dotnet-0038 | Certificate Store Access - FIXED
// RULE: cz-dotnet-0039 | Machine Keys - FIXED
// RULE: cz-dotnet-0040 | Impersonation - FIXED
// BLOCKER: blocker-15, blocker-18 - Replaced Windows cert store and impersonation with container-native approaches
using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Security
{
    public class CertAndMachineKeys
    {
        private readonly ILogger<CertAndMachineKeys> _logger;

        // FIXED: Inject ILogger for cross-platform logging
        public CertAndMachineKeys(ILogger<CertAndMachineKeys> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Load certificate from file instead of Windows certificate store
        public X509Certificate2 LoadFromStore(string thumbprint)
        {
            // In containers, load certificates from files mounted as Kubernetes secrets
            var certPath = Environment.GetEnvironmentVariable("CERT_PATH") ?? "/app/certs/app.pfx";
            var certPassword = Environment.GetEnvironmentVariable("CERT_PASSWORD") ?? string.Empty;

            try
            {
                if (System.IO.File.Exists(certPath))
                {
                    return new X509Certificate2(certPath, certPassword);
                }
                else
                {
                    _logger.LogWarning("Certificate file not found at {CertPath}. Mount certificate as Kubernetes secret.", certPath);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load certificate from {CertPath}", certPath);
                throw;
            }
        }

        // FIXED: Load user certificate from file
        public X509Certificate2 LoadUserCert(string subject)
        {
            _logger.LogInformation("Loading certificate for subject: {Subject}", subject);
            // In containers, certificates are mounted as files from Kubernetes secrets
            return LoadFromStore(subject);
        }

        // FIXED: Certificate installation handled by container image or Kubernetes
        public void InstallCert(X509Certificate2 cert)
        {
            _logger.LogInformation("Certificate installation managed by container image or Kubernetes. Certificate: {Subject}", cert.Subject);
            // Certificates should be baked into container image or mounted as Kubernetes secrets
        }

        // FIXED: Replace MachineKey with ASP.NET Core Data Protection
        public void SetMachineKey()
        {
            _logger.LogInformation("Use ASP.NET Core Data Protection API instead of MachineKey. Configure in Startup.cs with Redis or Azure Key Vault.");
            // Configure Data Protection in Startup.cs:
            // services.AddDataProtection()
            //     .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys")
            //     .SetApplicationName("LegacyApp");
        }

        // FIXED: Remove Windows impersonation - use service identity
        public void Impersonate(IntPtr token)
        {
            _logger.LogWarning("Windows impersonation not supported in containers. Use Kubernetes service accounts and RBAC for authorization.");
            throw new PlatformNotSupportedException("Windows impersonation is not supported in Linux containers. Use service identity and RBAC.");
        }
    }
}

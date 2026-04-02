// RULE: cz-dotnet-0036 | Windows Authentication - FIXED
// RULE: cz-dotnet-0040 | Impersonation - FIXED
// BLOCKER: blocker-16, blocker-19 - Replaced Windows Authentication with JWT/OIDC
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Security
{
    public class WindowsAuthentication
    {
        private readonly ILogger<WindowsAuthentication> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // FIXED: Inject IHttpContextAccessor for claims-based authentication
        public WindowsAuthentication(
            ILogger<WindowsAuthentication> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        // FIXED: Use claims-based authentication instead of WindowsIdentity
        public string GetCurrentUser()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                return user.Identity.Name ?? "anonymous";
            }
            return "anonymous";
        }

        // FIXED: Use claims-based role checking instead of Windows groups
        public bool IsInGroup(string role)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user != null)
            {
                return user.IsInRole(role);
            }
            return false;
        }

        // FIXED: Remove Windows impersonation - use service identity
        public void ImpersonateServiceAccount()
        {
            _logger.LogWarning("Windows impersonation not supported in containers. Use Kubernetes service accounts for service identity.");
            throw new PlatformNotSupportedException("Windows impersonation is not supported in Linux containers. Use service accounts and RBAC.");
        }

        // FIXED: Remove Windows token-based impersonation
        public object Impersonate(IntPtr token)
        {
            _logger.LogWarning("Windows token impersonation not supported in containers. Use claims-based authorization.");
            throw new PlatformNotSupportedException("Windows impersonation is not supported in Linux containers. Use claims-based authorization.");
        }
    }
}

// RULE: cz-dotnet-0022 | InProc Session State - FIXED
// BLOCKER: blocker-21 - Replaced InProc session with distributed Redis session
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.State
{
    public class InProcSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<InProcSession> _logger;

        // FIXED: Inject IHttpContextAccessor for ASP.NET Core session access
        public InProcSession(
            IHttpContextAccessor httpContextAccessor,
            ILogger<InProcSession> logger)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use distributed session (configured with Redis in Startup.cs)
        public void StoreCart(object cart)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetString("cart", System.Text.Json.JsonSerializer.Serialize(cart));
            }
        }

        // FIXED: Load from distributed session
        public object LoadCart()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                var cartJson = session.GetString("cart");
                if (!string.IsNullOrEmpty(cartJson))
                {
                    return System.Text.Json.JsonSerializer.Deserialize<object>(cartJson);
                }
            }
            return null;
        }

        // FIXED: Store user authentication in distributed session
        public void LoginUser(string userId, object perms)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetString("userId", userId);
                session.SetString("perms", System.Text.Json.JsonSerializer.Serialize(perms));
            }
        }

        // FIXED: Store wizard state in distributed session
        public void SetWizardStep(int step, object data)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetString($"step_{step}", System.Text.Json.JsonSerializer.Serialize(data));
            }
        }

        // FIXED: Clear distributed session
        public void Logout()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.Clear();
            }
        }
    }
}

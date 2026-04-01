// RULE: cz-dotnet-0051 | Service Discovery  (also covers 0052 ConfigMap/Secret)
using System; using System.Net.Http;
namespace SyntheticLegacyCZDotNetApp.Configuration
{
    public class ServiceDiscovery
    {
        private const string PaymentUrl   = "http://payment-svc.prod.corp.internal:8080/api"; // VIOLATION cz-dotnet-0051: hardcoded service URL — should use Kubernetes DNS (svc-name.namespace.svc.cluster.local) for container service discovery
        private const string InventoryUrl = "http://inventory.prod.corp.internal:8081/api/v1"; // VIOLATION cz-dotnet-0051: hardcoded inventory service URL — static corp DNS not resolvable inside Kubernetes pod network
        private const string AuthUrl      = "https://auth.prod.corp.internal/oauth2/token"; // VIOLATION cz-dotnet-0051: hardcoded auth service URL — corporate hostname not valid inside cluster, breaks container-to-container communication
        private static readonly HttpClient _http = new HttpClient();
        public string GetPaymentEndpoint() { return PaymentUrl; } // VIOLATION cz-dotnet-0051: returning hardcoded service URL — prevents environment-specific service routing via Kubernetes service discovery
        public void CallInventory(string id) { _http.GetStringAsync(InventoryUrl + "/stock/" + id).Wait(); } // VIOLATION cz-dotnet-0051: HTTP call to hardcoded corp URL — DNS not resolvable in container cluster network
        public string GetFromEnv(string key)
        {
            string val = System.Configuration.ConfigurationManager.AppSettings[key]; // VIOLATION cz-dotnet-0052: reading config from ConfigurationManager instead of IConfiguration — not compatible with Kubernetes ConfigMap environment variable injection
            return val ?? ""; // VIOLATION cz-dotnet-0052: fallback with no ConfigMap/Secret provider — application not wired to read Kubernetes-injected environment variables or mounted secrets
        }
        public void HardCodedSecretUsage()
        {
            string apiKey = "sk_live_HardCodedProductionKey_DoNotCommit"; // VIOLATION cz-dotnet-0052: inline secret literal instead of Kubernetes Secret reference — production key baked into container image
            _http.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey); // VIOLATION cz-dotnet-0052: using hardcoded secret in HTTP header — should be injected via Kubernetes Secret as environment variable
        }
    }
}

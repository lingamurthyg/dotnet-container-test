// RULE: cz-dotnet-0038 | Certificate Store Access  (also covers 0039 Machine Keys, 0040 Impersonation)
using System; using System.Security.Cryptography.X509Certificates; using System.Security.Principal;
namespace SyntheticLegacyCZDotNetApp.Security
{
    public class CertAndMachineKeys
    {
        public X509Certificate2 LoadFromStore(string thumbprint)
        {
            using var store = new X509Store(StoreName.My, StoreLocation.LocalMachine); // VIOLATION cz-dotnet-0038: X509Store(LocalMachine) — Windows certificate store not available in Linux containers
            store.Open(OpenFlags.ReadOnly); // VIOLATION cz-dotnet-0038: X509Store.Open — opening Windows certificate store throws on Linux container runtime
            return store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false)[0];
        }
        public X509Certificate2 LoadUserCert(string subject)
        {
            using var store = new X509Store(StoreName.My, StoreLocation.CurrentUser); // VIOLATION cz-dotnet-0038: X509Store(CurrentUser) — user-scoped certificate store absent in headless container environments
            store.Open(OpenFlags.ReadOnly);
            return store.Certificates.Find(X509FindType.FindBySubjectName, subject, false)[0]; // VIOLATION cz-dotnet-0038: finding cert by subject in Windows store — Windows cert store lookup fails in Linux containers
        }
        public void InstallCert(X509Certificate2 cert)
        {
            using var store = new X509Store(StoreName.Root, StoreLocation.LocalMachine); // VIOLATION cz-dotnet-0038: X509Store Root store write — installing CA cert into Windows store, unavailable in Linux containers
            store.Open(OpenFlags.ReadWrite);
            store.Add(cert); // VIOLATION cz-dotnet-0038: X509Store.Add — writing to Windows certificate store throws PlatformNotSupportedException on Linux containers
        }
        public void SetMachineKey()
        {
            System.Web.Security.MachineKey.Protect(new byte[0], "purpose"); // VIOLATION cz-dotnet-0039: MachineKey.Protect — machine key tied to Windows machine identity, not portable across container instances
        }
        public void Impersonate(IntPtr token)
        {
            using var ctx = System.Security.Principal.WindowsIdentity.Impersonate(token); // VIOLATION cz-dotnet-0040: WindowsIdentity.Impersonate with token — Windows impersonation fails in Linux containers, no equivalent container security primitive
        }
    }
}

// RULE: cz-dotnet-0036 | Windows Authentication
using System; using System.Security.Principal;
namespace SyntheticLegacyCZDotNetApp.Security
{
    public class WindowsAuthentication
    {
        public string GetCurrentUser()
        {
            return WindowsIdentity.GetCurrent().Name; // VIOLATION cz-dotnet-0036: WindowsIdentity.GetCurrent() — Windows identity APIs fail in Linux containers, throws PlatformNotSupportedException
        }
        public bool IsInGroup(string group)
        {
            var principal = new WindowsPrincipal(WindowsIdentity.GetCurrent()); // VIOLATION cz-dotnet-0036: new WindowsPrincipal(WindowsIdentity) — Windows principal/identity model unavailable in Linux containers
            return principal.IsInRole(group); // VIOLATION cz-dotnet-0036: WindowsPrincipal.IsInRole — Windows group membership check fails in Linux containers without Active Directory
        }
        public void ImpersonateServiceAccount()
        {
            using var ctx = WindowsIdentity.Impersonate(IntPtr.Zero); // VIOLATION cz-dotnet-0036: WindowsIdentity.Impersonate — Windows impersonation throws on Linux containers, no equivalent in container security model
        }
        public WindowsImpersonationContext Impersonate(IntPtr token)
        {
            var id = new WindowsIdentity(token); // VIOLATION cz-dotnet-0036: new WindowsIdentity(IntPtr) from token — Windows token-based identity not available in Linux containers
            return id.Impersonate(); // VIOLATION cz-dotnet-0036: WindowsIdentity.Impersonate() — throws PlatformNotSupportedException on Linux containers
        }
    }
}

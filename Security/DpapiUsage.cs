// RULE: cz-dotnet-0037 | DPAPI Usage
using System; using System.Security.Cryptography;
namespace SyntheticLegacyCZDotNetApp.Security
{
    public class DpapiUsage
    {
        public byte[] ProtectData(byte[] data)
        {
            return ProtectedData.Protect(data, null, DataProtectionScope.LocalMachine); // VIOLATION cz-dotnet-0037: ProtectedData.Protect(LocalMachine) — DPAPI LocalMachine scope unavailable in Linux containers, throws PlatformNotSupportedException
        }
        public byte[] UnprotectData(byte[] cipher)
        {
            return ProtectedData.Unprotect(cipher, null, DataProtectionScope.LocalMachine); // VIOLATION cz-dotnet-0037: ProtectedData.Unprotect(LocalMachine) — DPAPI decryption not available in Linux containers
        }
        public byte[] ProtectCurrentUser(byte[] data)
        {
            return ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser); // VIOLATION cz-dotnet-0037: ProtectedData.Protect(CurrentUser) — DPAPI CurrentUser scope fails in Linux containers and headless container environments
        }
        public string EncryptPassword(string pwd)
        {
            byte[] enc = ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(pwd), null, DataProtectionScope.LocalMachine); // VIOLATION cz-dotnet-0037: DPAPI password encryption — Windows Data Protection API not portable to Linux container OS
            return Convert.ToBase64String(enc);
        }
    }
}

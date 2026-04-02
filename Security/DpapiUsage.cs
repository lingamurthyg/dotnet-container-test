// RULE: cz-dotnet-0037 | DPAPI Usage - FIXED
// BLOCKER: blocker-17 - Replaced DPAPI with ASP.NET Core Data Protection
using System;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Security
{
    public class DpapiUsage
    {
        private readonly IDataProtectionProvider _dataProtectionProvider;
        private readonly ILogger<DpapiUsage> _logger;

        // FIXED: Inject ASP.NET Core Data Protection instead of DPAPI
        public DpapiUsage(
            IDataProtectionProvider dataProtectionProvider,
            ILogger<DpapiUsage> logger)
        {
            _dataProtectionProvider = dataProtectionProvider ?? throw new ArgumentNullException(nameof(dataProtectionProvider));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Use Data Protection API instead of DPAPI
        public byte[] ProtectData(byte[] data)
        {
            var protector = _dataProtectionProvider.CreateProtector("LegacyApp.DataProtection");
            return protector.Protect(data);
        }

        // FIXED: Use Data Protection API for decryption
        public byte[] UnprotectData(byte[] cipher)
        {
            var protector = _dataProtectionProvider.CreateProtector("LegacyApp.DataProtection");
            return protector.Unprotect(cipher);
        }

        // FIXED: Use Data Protection API with user-specific purpose
        public byte[] ProtectCurrentUser(byte[] data)
        {
            var protector = _dataProtectionProvider.CreateProtector("LegacyApp.UserData");
            return protector.Protect(data);
        }

        // FIXED: Use Data Protection API for password encryption
        public string EncryptPassword(string pwd)
        {
            var protector = _dataProtectionProvider.CreateProtector("LegacyApp.Passwords");
            var encrypted = protector.Protect(Encoding.UTF8.GetBytes(pwd));
            return Convert.ToBase64String(encrypted);
        }

        // Additional method for password decryption
        public string DecryptPassword(string encryptedPwd)
        {
            var protector = _dataProtectionProvider.CreateProtector("LegacyApp.Passwords");
            var decrypted = protector.Unprotect(Convert.FromBase64String(encryptedPwd));
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}

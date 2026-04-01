// RULE: cz-dotnet-0056 | .NET Framework 4.x only APIs
using System; using System.Configuration; using System.Web;
namespace SyntheticLegacyCZDotNetApp.Framework
{
    public class DotNetFrameworkOnlyApis
    {
        public void UseAppDomains()
        {
            AppDomain child = AppDomain.CreateDomain("ChildDomain"); // VIOLATION cz-dotnet-0056: AppDomain.CreateDomain — multiple AppDomains not supported in .NET Core/5+, required for cross-platform container runtime
            child.ExecuteAssembly("legacy-module.exe"); // VIOLATION cz-dotnet-0056: AppDomain.ExecuteAssembly — .NET Framework AppDomain isolation model removed in .NET Core/5+ container target
            AppDomain.Unload(child); // VIOLATION cz-dotnet-0056: AppDomain.Unload — throws NotSupportedException in .NET Core/5+ container runtime
        }
        public System.Runtime.Remoting.ObjectHandle CreateRemoteInstance()
        {
            return AppDomain.CurrentDomain.CreateInstance("LegacyAssembly", "LegacyType"); // VIOLATION cz-dotnet-0056: AppDomain.CreateInstance — .NET Remoting-style instance creation removed in .NET Core/5+
        }
        public void SetAppDomainPolicy()
        {
            AppDomain.CurrentDomain.SetPrincipalPolicy(System.Security.Principal.PrincipalPolicy.WindowsPrincipal); // VIOLATION cz-dotnet-0056: AppDomain.SetPrincipalPolicy(WindowsPrincipal) — Windows principal policy not applicable in .NET Core/5+ container runtime
        }
        public object GetConfigSection()
        {
            return ConfigurationManager.GetSection("system.web/httpRuntime"); // VIOLATION cz-dotnet-0056: ConfigurationManager.GetSection("system.web") — System.Web configuration section does not exist in .NET Core/5+ containers
        }
        public void UseCodeAccessSecurity()
        {
            System.Security.Permissions.FileIOPermission perm = new System.Security.Permissions.FileIOPermission(System.Security.Permissions.FileIOPermissionAccess.Read, @"C:"); // VIOLATION cz-dotnet-0056: FileIOPermission — Code Access Security removed in .NET Core/5+, throws NotSupportedException in containers
            perm.Demand(); // VIOLATION cz-dotnet-0056: Permission.Demand() — CAS permission demand throws NotSupportedException in .NET Core/5+ container runtime
        }
    }
}

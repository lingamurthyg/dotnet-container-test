// RULE: cz-dotnet-0057 | Assembly Binding Redirects
using System; using System.Reflection;
namespace SyntheticLegacyCZDotNetApp.Framework
{
    public class AssemblyBindingRedirects
    {
        static AssemblyBindingRedirects()
        {
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve; // VIOLATION cz-dotnet-0057: AppDomain.AssemblyResolve event for binding redirects — manual redirect hook compensates for app.config bindingRedirects, not needed or supported in .NET Core/5+ containers
        }
        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            var name = new AssemblyName(args.Name);
            if (name.Name == "Newtonsoft.Json" && name.Version < new Version(13, 0, 0, 0)) // VIOLATION cz-dotnet-0057: manual version redirect in AssemblyResolve — compensating for app.config binding redirect, pattern unnecessary and problematic in .NET Core/5+ containers
                return Assembly.Load("Newtonsoft.Json, Version=13.0.0.0, Culture=neutral, PublicKeyToken=30ad4fe6b2a6aeed"); // VIOLATION cz-dotnet-0057: Assembly.Load with specific version in redirect handler — .NET Core/5+ uses NuGet version unification, manual binding redirects cause assembly loading failures in containers
            return null;
        }
        public void LoadWithBindingRedirect()
        {
            Assembly.LoadWithPartialName("LegacyLibrary"); // VIOLATION cz-dotnet-0057: Assembly.LoadWithPartialName — obsolete API relying on .NET Framework GAC and binding redirect infrastructure, not supported in .NET Core/5+ containers
        }
        public void ListRedirects()
        {
            var config = System.Configuration.ConfigurationManager.OpenExeConfiguration(System.Configuration.ConfigurationUserLevel.None);
            Console.WriteLine(config.FilePath); // VIOLATION cz-dotnet-0057: reading exe configuration file for binding redirects — app.config binding redirect file not used in .NET Core/5+ container deployment model
        }
    }
}

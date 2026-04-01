// RULE: cz-dotnet-0047 | Assembly Scanning  (also 0048 Culture Dependencies)
using System; using System.Reflection; using System.Globalization;
namespace SyntheticLegacyCZDotNetApp.Runtime
{
    public class AssemblyScanning
    {
        public void ScanAllAssemblies()
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies()) // VIOLATION cz-dotnet-0047: AppDomain.CurrentDomain.GetAssemblies() — assembly scanning may fail in single-file container deployments or trimmed runtimes
                Console.WriteLine(a.FullName);
        }
        public Type FindPlugin(string typeName)
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies()) // VIOLATION cz-dotnet-0047: scanning loaded assemblies for plugin types — plugin discovery via reflection fails in ReadyToRun/NativeAOT container images
                foreach (Type t in a.GetTypes()) // VIOLATION cz-dotnet-0047: Assembly.GetTypes() in loop — throws ReflectionTypeLoadException for assemblies not fully loaded in container image
                    if (t.Name == typeName) return t;
            return null;
        }
        public void LoadFromPath()
        {
            Assembly.LoadFrom(@"C:\LegacyApp\Plugins\legacy-plugin.dll"); // VIOLATION cz-dotnet-0047: Assembly.LoadFrom with absolute Windows path — assembly path absent in Linux container filesystem
        }
        public void SetCulture()
        {
            CultureInfo.CurrentCulture = new CultureInfo("en-US"); // VIOLATION cz-dotnet-0048: mutating CultureInfo.CurrentCulture — assumes en-US locale, fails if container image does not have ICU data installed
            CultureInfo.CurrentUICulture = new CultureInfo("en-US"); // VIOLATION cz-dotnet-0048: mutating CurrentUICulture — culture-specific formatting assumes locale data present in container base image
        }
        public string FormatDateAssumingCulture(DateTime dt)
        {
            return dt.ToString("D", new CultureInfo("fr-FR")); // VIOLATION cz-dotnet-0048: explicit CultureInfo("fr-FR") without checking availability — culture data may not be installed in minimal container image
        }
    }
}

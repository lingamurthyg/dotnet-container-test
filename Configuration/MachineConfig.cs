// RULE: cz-dotnet-0021 | Machine.config References
using System; using System.Configuration;
namespace SyntheticLegacyCZDotNetApp.Configuration
{
    public class MachineConfig
    {
        public object GetMachineSection()
        {
            return ConfigurationManager.GetSection("system.net/connectionManagement"); // VIOLATION cz-dotnet-0021: ConfigurationManager.GetSection for machine-level section — Machine.config machine-wide config not present in container images
        }
        public void ReadMachineConfigFile()
        {
            string path = System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory() + "machine.config"; // VIOLATION cz-dotnet-0021: constructing machine.config file path — Machine.config concept does not exist in .NET Core/5+ containers
            var doc = new System.Xml.XmlDocument();
            doc.Load(path); // VIOLATION cz-dotnet-0021: loading machine.config XML — file does not exist in .NET Core container, throws FileNotFoundException
        }
        public System.Configuration.Configuration OpenMachineConfig()
        {
            return ConfigurationManager.OpenMachineConfiguration(); // VIOLATION cz-dotnet-0021: ConfigurationManager.OpenMachineConfiguration() — machine-wide configuration not available in container environments
        }
    }
}

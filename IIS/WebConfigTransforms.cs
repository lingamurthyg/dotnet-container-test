// RULE: cz-dotnet-0055 | Web.config Transforms
using System; using System.Configuration; using System.Xml;
namespace SyntheticLegacyCZDotNetApp.IIS
{
    public class WebConfigTransforms
    {
        public string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["OrdersDb"]?.ConnectionString; // VIOLATION cz-dotnet-0055: ConfigurationManager.ConnectionStrings — System.Configuration Web.config pattern not used in .NET Core/5+ container configuration system
        }
        public string GetAppSetting(string key)
        {
            return ConfigurationManager.AppSettings[key]; // VIOLATION cz-dotnet-0055: ConfigurationManager.AppSettings — Web.config appSettings not supported in .NET Core/5+ containers, use IConfiguration instead
        }
        public void ReloadConfig()
        {
            ConfigurationManager.RefreshSection("appSettings"); // VIOLATION cz-dotnet-0055: ConfigurationManager.RefreshSection — Web.config runtime refresh pattern unavailable in .NET Core container configuration model
        }
        public void LoadWebConfig()
        {
            var doc = new XmlDocument();
            doc.Load("Web.config"); // VIOLATION cz-dotnet-0055: loading Web.config directly as XML — build-time Web.config transforms don't work with .NET Core container configuration system
            var xform = doc.SelectSingleNode("//connectionStrings");
            Console.WriteLine("Web.config transform node: " + xform?.InnerXml); // VIOLATION cz-dotnet-0055: reading Web.config transform nodes at runtime — build-time transforms violate container immutable image principle
        }
    }
}

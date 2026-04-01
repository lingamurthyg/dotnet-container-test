// RULE: cz-dotnet-0028 | File-based AppSettings  (also covers 0029 transforms, 0030 secrets)
using System; using System.Configuration; using System.IO;
namespace SyntheticLegacyCZDotNetApp.Configuration
{
    public class FileBasedAppSettings
    {
        public string GetServiceUrl()  { return ConfigurationManager.AppSettings["ServiceUrl"]; } // VIOLATION cz-dotnet-0028: ConfigurationManager.AppSettings — file-based app.config settings not portable to container environment variable model
        public string GetApiKey()      { return ConfigurationManager.AppSettings["ApiKey"]; } // VIOLATION cz-dotnet-0028: reading API key from app.config AppSettings — key bundled in container image, cannot be injected at runtime
        public void LoadTransformConfig()
        {
            string env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            string xfm = $"Web.{env}.config"; // VIOLATION cz-dotnet-0029: Web.{env}.config build-time transform filename — transform files only work at build time, not valid runtime config strategy for containers
            if (File.Exists(xfm)) { var doc = new System.Xml.XmlDocument(); doc.Load(xfm); } // VIOLATION cz-dotnet-0029: loading Web.{env}.config at runtime — build-time environment transforms violate container immutable image and 12-factor config principles
        }
        public string ReadLocalSecret(string name)
        {
            string secretsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "secrets.json"); // VIOLATION cz-dotnet-0030: reading secrets.json from application base directory — secrets bundled in container image layers, security vulnerability
            if (File.Exists(secretsFile)) return File.ReadAllText(secretsFile); // VIOLATION cz-dotnet-0030: File.ReadAllText on local secrets file — plaintext secrets in container image, visible via docker inspect/layer extraction
            string appConfig = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            return File.ReadAllText(appConfig); // VIOLATION cz-dotnet-0030: reading appsettings.json with embedded secrets — config file with secrets baked into container image, use Kubernetes Secret instead
        }
    }
}

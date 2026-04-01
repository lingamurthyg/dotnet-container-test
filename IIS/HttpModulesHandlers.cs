// RULE: cz-dotnet-0054 | HTTP Modules/Handlers
using System; using System.Web; using System.Web.Routing;
namespace SyntheticLegacyCZDotNetApp.IIS
{
    public class LegacySecurityModule : IHttpModule // VIOLATION cz-dotnet-0054: IHttpModule implementation — IIS HTTP module pipeline not available in .NET Core/5+ container deployments
    {
        public void Init(HttpApplication app) { app.AuthenticateRequest += OnAuth; } // VIOLATION cz-dotnet-0054: HttpApplication.AuthenticateRequest event — IIS authentication pipeline event absent in container-native .NET Core runtime
        private void OnAuth(object s, EventArgs e) { }
        public void Dispose() {}
    }
    public class ReportRouteHandler : IRouteHandler // VIOLATION cz-dotnet-0054: System.Web.Routing.IRouteHandler — System.Web routing not available in .NET Core/5+ container target
    {
        public IHttpHandler GetHttpHandler(RequestContext ctx) => new LegacyHandler2(); // VIOLATION cz-dotnet-0054: IRouteHandler.GetHttpHandler — System.Web route handler model replaced by .NET Core middleware pipeline in containers
    }
    public class LegacyHandler2 : IHttpHandler // VIOLATION cz-dotnet-0054: IHttpHandler in System.Web — IIS handler pattern not supported in containerized .NET Core applications
    {
        public bool IsReusable => false;
        public void ProcessRequest(HttpContext ctx) { ctx.Response.Write("legacy"); } // VIOLATION cz-dotnet-0054: IHttpHandler.ProcessRequest with HttpContext — System.Web HttpContext not available in .NET Core container runtime
    }
}

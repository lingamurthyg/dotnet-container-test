// RULE: cz-dotnet-0020 | IIS Dependencies
using System; using System.Web;
namespace SyntheticLegacyCZDotNetApp.IIS
{
    public class RequestAuditModule : IHttpModule // VIOLATION cz-dotnet-0020: implementing IHttpModule — IIS HTTP pipeline component, not available in containerized .NET Core applications
    {
        public void Init(HttpApplication ctx)
        {
            ctx.BeginRequest += (s, e) => HttpContext.Current.Items["start"] = DateTime.UtcNow; // VIOLATION cz-dotnet-0020: HttpApplication.BeginRequest event — IIS pipeline event, does not exist in Kestrel-hosted containers
            ctx.EndRequest   += (s, e) => Console.WriteLine("Duration: " + (DateTime.UtcNow - (DateTime)HttpContext.Current.Items["start"])); // VIOLATION cz-dotnet-0020: HttpApplication.EndRequest event — IIS-specific pipeline hook unavailable in container-native Kestrel host
        }
        public void Dispose() {}
    }
    public class LegacyHandler : IHttpHandler // VIOLATION cz-dotnet-0020: implementing IHttpHandler — IIS handler model replaced by middleware in .NET Core/5+ containers
    {
        public bool IsReusable => false;
        public void ProcessRequest(HttpContext ctx)
        {
            string pool = ctx.Request.ServerVariables["APP_POOL_ID"]; // VIOLATION cz-dotnet-0020: IIS ServerVariables["APP_POOL_ID"] — IIS server variable not present in containerized Kestrel host
            ctx.Response.End(); // VIOLATION cz-dotnet-0020: HttpResponse.End() — IIS-specific response termination pattern not available in .NET Core container runtime
        }
    }
}

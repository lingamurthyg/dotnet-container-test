// RULE: cz-dotnet-0053 | Global.asax Dependencies
using System; using System.Web;
namespace SyntheticLegacyCZDotNetApp.IIS
{
    public class GlobalApplication : HttpApplication // VIOLATION cz-dotnet-0053: inheriting HttpApplication for Global.asax — Global.asax lifecycle does not exist in .NET Core/5+ required for containerization
    {
        protected void Application_Start(object sender, EventArgs e) { Console.WriteLine("App_Start from Global.asax"); } // VIOLATION cz-dotnet-0053: Application_Start event handler — Global.asax event not called in .NET Core/5+ container runtime
        protected void Application_End(object sender, EventArgs e) { Console.WriteLine("App_End from Global.asax"); } // VIOLATION cz-dotnet-0053: Application_End event handler — Global.asax lifecycle event absent in .NET Core containers
        protected void Application_Error(object sender, EventArgs e) { Console.WriteLine("Unhandled: " + Server.GetLastError()?.Message); } // VIOLATION cz-dotnet-0053: Application_Error from Global.asax — error handling pattern not supported in containerized .NET Core applications
        protected void Session_Start(object sender, EventArgs e) { Console.WriteLine("Session_Start from Global.asax"); } // VIOLATION cz-dotnet-0053: Session_Start Global.asax event — ASP.NET session events not available in .NET Core container runtime
        protected void Application_BeginRequest(object sender, EventArgs e) { } // VIOLATION cz-dotnet-0053: Application_BeginRequest — Global.asax request lifecycle events replaced by middleware in .NET Core/5+ containers
    }
}

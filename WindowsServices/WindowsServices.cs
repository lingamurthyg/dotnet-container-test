// RULE: cz-dotnet-0009 | Windows Services
using System; using System.ServiceProcess;
namespace SyntheticLegacyCZDotNetApp.WindowsServices
{
    public class OrderProcessingService : ServiceBase // VIOLATION cz-dotnet-0009: inheriting ServiceBase — Windows Service host model requires SCM, not available in container runtimes
    {
        public OrderProcessingService() { ServiceName = "LegacyOrderProcessor"; CanStop = true; AutoLog = true; } // VIOLATION cz-dotnet-0009: ServiceBase constructor with ServiceName — SCM-registered service name, meaningless in container deployment
        protected override void OnStart(string[] args) { Console.WriteLine("SCM OnStart called"); } // VIOLATION cz-dotnet-0009: override OnStart — Windows SCM lifecycle hook has no equivalent in container orchestrators
        protected override void OnStop() { Console.WriteLine("SCM OnStop called"); } // VIOLATION cz-dotnet-0009: override OnStop — Windows SCM stop signal, container uses SIGTERM instead
        protected override void OnPause() { Console.WriteLine("SCM OnPause called"); } // VIOLATION cz-dotnet-0009: override OnPause — SCM pause/continue have no container equivalent
        protected override void OnCustomCommand(int cmd) { Console.WriteLine("Custom SCM cmd: " + cmd); } // VIOLATION cz-dotnet-0009: override OnCustomCommand — Windows SCM custom control codes unavailable in container environments
    }
    public class ServiceEntry
    {
        public static void Main() { ServiceBase.Run(new OrderProcessingService()); } // VIOLATION cz-dotnet-0009: ServiceBase.Run — registers with Windows SCM, crashes immediately in Linux containers
    }
}

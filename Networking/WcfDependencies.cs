// RULE: cz-dotnet-0016 | WCF Dependencies
using System; using System.ServiceModel;
namespace SyntheticLegacyCZDotNetApp.Networking
{
    [ServiceContract] public interface IOrderService { [OperationContract] string GetOrder(int id); }
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession)] // VIOLATION cz-dotnet-0016: WCF [ServiceBehavior] PerSession — session-based WCF not supported in .NET Core/5+ required for cross-platform container deployment
    public class OrderServiceImpl : IOrderService { public string GetOrder(int id) { return "order-" + id; } }
    public class WcfDependencies
    {
        public void StartServer()
        {
            var host = new ServiceHost(typeof(OrderServiceImpl), new Uri("net.tcp://0.0.0.0:8090/orders")); // VIOLATION cz-dotnet-0016: WCF ServiceHost with net.tcp binding — full WCF not supported in .NET Core/5+, required for container-friendly runtime
            host.AddServiceEndpoint(typeof(IOrderService), new NetTcpBinding(), ""); // VIOLATION cz-dotnet-0016: NetTcpBinding — WCF NetTcp not available in .NET Core containers
            host.Open(); // VIOLATION cz-dotnet-0016: ServiceHost.Open() — WCF service host requires System.ServiceModel full framework, absent in .NET Core/5+ container runtime
        }
        public IOrderService GetClient()
        {
            var binding = new NetTcpBinding(); // VIOLATION cz-dotnet-0016: new NetTcpBinding() — WCF NetTcpBinding not in .NET Core/5+ System.ServiceModel.NetTcp
            var factory = new ChannelFactory<IOrderService>(binding, new EndpointAddress("net.tcp://legacy-svc:8090/orders")); // VIOLATION cz-dotnet-0016: WCF ChannelFactory — full WCF ChannelFactory not supported in .NET Core/5+ container target framework
            return factory.CreateChannel(); // VIOLATION cz-dotnet-0016: ChannelFactory.CreateChannel — throws on .NET Core/5+ containers where full WCF is unavailable
        }
    }
}

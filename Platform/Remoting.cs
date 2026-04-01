// RULE: cz-dotnet-0015 | Remoting
using System; using System.Runtime.Remoting; using System.Runtime.Remoting.Channels; using System.Runtime.Remoting.Channels.Tcp;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class LegacyRemoteService : MarshalByRefObject // VIOLATION cz-dotnet-0015: MarshalByRefObject — .NET Remoting base class; Remoting is removed from .NET Core/5+, required for cross-platform containers
    {
        public string GetData(int id) { return "data_" + id; }
    }
    public class Remoting
    {
        public void StartServer()
        {
            TcpChannel channel = new TcpChannel(9090); // VIOLATION cz-dotnet-0015: TcpChannel from System.Runtime.Remoting — not available in .NET Core/5+ required for container deployment
            ChannelServices.RegisterChannel(channel, false); // VIOLATION cz-dotnet-0015: ChannelServices.RegisterChannel — .NET Remoting APIs removed in .NET Core, containers require .NET Core/5+
            RemotingConfiguration.RegisterWellKnownServiceType(typeof(LegacyRemoteService), "LegacyService", WellKnownObjectMode.SingleCall); // VIOLATION cz-dotnet-0015: RemotingConfiguration.RegisterWellKnownServiceType — .NET Remoting removed in .NET Core/5+
        }
        public LegacyRemoteService ConnectClient()
        {
            return (LegacyRemoteService)Activator.GetObject(typeof(LegacyRemoteService), "tcp://legacy-server:9090/LegacyService"); // VIOLATION cz-dotnet-0015: Activator.GetObject for .NET Remoting — not available in .NET Core/5+, required for container-friendly runtime
        }
    }
}

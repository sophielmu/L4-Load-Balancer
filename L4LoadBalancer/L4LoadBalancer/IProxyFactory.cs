using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public interface IProxyFactory
    {
        IProxy CreateProxy(TcpClient client, IPEndPoint endpoint);
    }
}

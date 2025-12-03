using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public interface IProxyFactory
    {
        Proxy CreateProxy(TcpClient client, IPEndPoint endpoint);
    }
}

using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class ProxyFactory : IProxyFactory
    {
        public Proxy CreateProxy(TcpClient client, IPEndPoint endpoint)
        {
            return new Proxy(client, endpoint);
        }
    }
}

using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class ProxyFactory : IProxyFactory
    {
        public IProxy CreateProxy(TcpClient client, IPEndPoint endpoint)
        {
            return new Proxy(client, new TcpClient(), endpoint);
        }
    }
}

using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class TcpListenerFactory : ITcpListenerFactory
    {
        public ITcpListener Create(IPAddress address, int port)
        {
            return new TcpListenerWrapper(address, port);
        }
    }
}

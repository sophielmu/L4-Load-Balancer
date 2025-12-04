using System.Net;

namespace L4LoadBalancer
{
    public interface ITcpListenerFactory
    {
        ITcpListener Create(IPAddress address, int port);
    }
}

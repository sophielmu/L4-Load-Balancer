using System.Net.Sockets;

namespace L4LoadBalancer
{
    public interface ITcpListener
    {
        void Start();
        void Stop();
        Task<TcpClient> AcceptTcpClientAsync(CancellationToken token);
    }
}

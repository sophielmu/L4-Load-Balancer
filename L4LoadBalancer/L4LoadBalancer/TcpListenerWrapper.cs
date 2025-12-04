using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class TcpListenerWrapper : ITcpListener
    {
        private readonly TcpListener _listener;
        public TcpListenerWrapper(IPAddress address, int port)
        {
            _listener = new TcpListener(address, port);
        }
        public Task<TcpClient> AcceptTcpClientAsync(CancellationToken token) =>
            _listener.AcceptTcpClientAsync(token).AsTask();

        public void Start()
        {
            _listener.Start();
        }

        public void Stop()
        {
            _listener.Stop();
        }
    }
}

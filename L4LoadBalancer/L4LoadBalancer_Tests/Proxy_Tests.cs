using L4LoadBalancer;
using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer_Tests
{
    public class Proxy_Tests
    {
        private static int ReservePort()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            var port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return port;
        }

        [Fact]
        public async Task RunAsync_Does_Not_Throw_When_Backend_Is_Unreachable()
        {
            int unusedPort = ReservePort();

            var client = new TcpClient();
            var backendClient = new TcpClient();
            var endpoint = new IPEndPoint(IPAddress.Loopback, unusedPort);

            var proxy = new Proxy(client, backendClient, endpoint);

            await proxy.RunAsync(CancellationToken.None);
        }

        [Fact]
        public async Task RunAsync_Should_Stop_Gracefully_When_Cancelled()
        {
            int backendPort = ReservePort();
            var backendListener = new TcpListener(IPAddress.Loopback, backendPort);
            backendListener.Start();

            var client = new TcpClient();
            await client.ConnectAsync(IPAddress.Loopback, backendPort);

            var backendClientForProxy = new TcpClient();
            var endpoint = new IPEndPoint(IPAddress.Loopback, backendPort);

            var proxy = new Proxy(client, backendClientForProxy, endpoint);

            var cts = new CancellationTokenSource();

            var task = proxy.RunAsync(cts.Token);

            cts.CancelAfter(100);

            await Task.Delay(200);

            Assert.True(task.IsCompleted);

            backendListener.Stop();
        }
    }
}

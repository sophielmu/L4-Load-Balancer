using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class Proxy
    {
        private readonly TcpClient _tcpClient;
        private readonly IPEndPoint _endpoint;
        public Proxy(TcpClient tcpClient, IPEndPoint endpoint)
        {
            _tcpClient = tcpClient;
            _endpoint = endpoint;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var backendClient = new TcpClient();
                await backendClient.ConnectAsync(_endpoint, cancellationToken);

                using var clientStream = _tcpClient.GetStream();
                using var backendStream = backendClient.GetStream();

                var clientTask = clientStream.CopyToAsync(backendStream, cancellationToken);
                var backendTask = backendStream.CopyToAsync(clientStream, cancellationToken);

                backendClient.Close();
                _tcpClient.Close();

                await Task.WhenAll(clientTask, backendTask);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Stopping {nameof(Proxy)}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in {nameof(Proxy)}: {ex.Message}");
            }
            finally
            {
                _tcpClient.Close();
            }
        }
    }
}

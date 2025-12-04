using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class Proxy : IProxy
    {
        private readonly TcpClient _client;
        private readonly TcpClient _backendClient;
        private readonly IPEndPoint _endpoint;
        public Proxy(TcpClient client, TcpClient backendClient, IPEndPoint endpoint)
        {
            _client = client;
            _backendClient = backendClient;
            _endpoint = endpoint;
        }

        /// <summary>
        /// Runs the proxy to forward data between the client and the backend server, closing the connection 
        /// when complete.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _backendClient.ConnectAsync(_endpoint, cancellationToken);

                using var clientStream = _client.GetStream();
                using var backendStream = _backendClient.GetStream();

                var clientTask = clientStream.CopyToAsync(backendStream, cancellationToken);
                var backendTask = backendStream.CopyToAsync(clientStream, cancellationToken);

                _backendClient.Close();
                _client.Close();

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
                _client.Close();
                _backendClient.Close();
            }
        }
    }
}

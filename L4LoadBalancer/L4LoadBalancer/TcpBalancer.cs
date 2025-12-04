using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer
{
    public class TcpBalancer
    {
        private readonly int _port;
        private readonly IPAddress _localAddress;
        private readonly IServiceManager _serviceManager;
        private readonly IProxyFactory _proxyFactory;
        private readonly ITcpListenerFactory _listenerFactory;

        private readonly List<Task> _activeProxies = new();
        public TcpBalancer(int port, IPAddress localAddress, IServiceManager serviceManager, IProxyFactory proxyFactory,
            ITcpListenerFactory listenerFactory)
        {
            _port = port;
            _localAddress = localAddress;
            _serviceManager = serviceManager;
            _proxyFactory = proxyFactory;
            _listenerFactory = listenerFactory;
        }
        /// <summary>
        /// Accepts incoming TCP connections and proxies them to backend services.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            var listener = _listenerFactory.Create(_localAddress, _port);
            listener.Start();
            Console.WriteLine("Starting load balancer.");

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    TcpClient client = await listener.AcceptTcpClientAsync(cancellationToken);

                    var service = _serviceManager.GetNextService();
                    if (service == null)
                    {
                        Console.WriteLine($"No backend services available.");
                        client.Close();
                        continue;
                    }

                    var proxy = _proxyFactory.CreateProxy(client, service.EndPoint);

                    var proxyTask = RunProxyAsync(proxy, cancellationToken);
                    _activeProxies.Add(proxyTask);
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Stopping {nameof(TcpBalancer)}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception thrown in {nameof(TcpBalancer)}.{nameof(RunAsync)}, ex: {ex}");
            }
            finally 
            { 
                listener.Stop();

                await Task.WhenAll(_activeProxies);
            }
        }

        private async Task RunProxyAsync(IProxy proxy, CancellationToken cancellationToken)
        {
            try
            {
                await proxy.RunAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while runing proxy, ex: {ex}");
            }
        }
    }
}

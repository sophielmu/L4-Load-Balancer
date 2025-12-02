using System.Net.Sockets;

namespace L4LoadBalancer
{
    /// <summary>
    /// Periodically checks the health of backend services we want to route to.
    /// </summary>
    public class HealthCheckService
    {
        private readonly IServiceManager _serviceManager;
        private readonly int _healthCheckIntervalMs = 10000;

        public HealthCheckService(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    foreach (var service in _serviceManager.GetServices())
                    {
                        var isHealthy = await IsServiceHealthyAsync(service, cancellationToken);
                        if (isHealthy && !service.IsHealthy())
                        {
                            service.MarkHealthy();
                        }
                        else if (!isHealthy && service.IsHealthy())
                        {
                            service.MarkUnhealthy();
                        }
                    }

                    // Wait before we check backend service health again.
                    await Task.Delay(_healthCheckIntervalMs, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Stopping {nameof(HealthCheckService)}.");
            }
        }

        private async Task<bool> IsServiceHealthyAsync(Service service, CancellationToken cancellationToken)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(service.EndPoint, cancellationToken);
                return client.Connected;
            }
            catch
            {
                return false;
            }
        }
    }
}

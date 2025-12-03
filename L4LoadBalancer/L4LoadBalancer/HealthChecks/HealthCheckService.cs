namespace L4LoadBalancer.HealthChecks
{
    /// <summary>
    /// Periodically checks the health of backend services we want to route to.
    /// </summary>
    public class HealthCheckService
    {
        private readonly IServiceManager _serviceManager;
        private readonly IHealthProbe _healthProbe;
        private readonly IDelayProvider _delayProvider;
        private readonly int _healthCheckIntervalMilliseconds;

        public HealthCheckService(IServiceManager serviceManager, IHealthProbe healthProbe, IDelayProvider delayProvider, 
            int healthCheckIntervalMilliseconds)
        {
            _serviceManager = serviceManager;
            _healthProbe = healthProbe;
            _delayProvider = delayProvider;
            _healthCheckIntervalMilliseconds = healthCheckIntervalMilliseconds;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    foreach (var service in _serviceManager.GetServices())
                    {
                        var isHealthy = await _healthProbe.IsHealthyAsync(service, cancellationToken);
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
                    await _delayProvider.Delay(_healthCheckIntervalMilliseconds, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Stopping {nameof(HealthCheckService)}.");
            }
        }
    }
}

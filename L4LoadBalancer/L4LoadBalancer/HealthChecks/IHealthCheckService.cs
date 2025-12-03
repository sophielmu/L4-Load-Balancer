namespace L4LoadBalancer.HealthChecks
{
    public interface IHealthCheckService
    {
        Task RunAsync(CancellationToken cancellationToken);
    }
}

namespace L4LoadBalancer
{
    public interface IHealthCheckService
    {
        Task RunAsync(CancellationToken cancellationToken);
    }
}

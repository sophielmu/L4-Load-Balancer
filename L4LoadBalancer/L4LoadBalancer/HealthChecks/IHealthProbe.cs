namespace L4LoadBalancer.HealthChecks
{
    public interface IHealthProbe
    {
        Task<bool> IsHealthyAsync(Service service, CancellationToken token);
    }
}

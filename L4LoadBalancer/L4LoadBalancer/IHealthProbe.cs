namespace L4LoadBalancer
{
    public interface IHealthProbe
    {
        Task<bool> IsHealthyAsync(Service service, CancellationToken token);
    }
}

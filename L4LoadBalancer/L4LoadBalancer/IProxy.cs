namespace L4LoadBalancer
{
    public interface IProxy
    {
        Task RunAsync(CancellationToken cancellationToken);
    }
}

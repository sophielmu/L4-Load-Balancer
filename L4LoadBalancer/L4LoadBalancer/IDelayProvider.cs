namespace L4LoadBalancer
{
    public interface IDelayProvider
    {
        Task Delay(int milliseconds, CancellationToken cts);
    }
}

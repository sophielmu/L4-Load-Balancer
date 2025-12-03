namespace L4LoadBalancer
{
    public class DelayProvider : IDelayProvider
    {
        public Task Delay(int milliseconds, CancellationToken cancellationToken)
        {
            return Task.Delay(milliseconds, cancellationToken);
        }
    }
}

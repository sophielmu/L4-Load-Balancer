using System.Net.Sockets;

namespace L4LoadBalancer.HealthChecks
{
    public class HealthProbe : IHealthProbe
    {
        public async Task<bool> IsHealthyAsync(Service service, CancellationToken token)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(service.EndPoint, token);
                return client.Connected;
            }
            catch
            {
                return false;
            }
        }
    }
}

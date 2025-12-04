using L4LoadBalancer;
using L4LoadBalancer.HealthChecks;
using System.Net;

public class Program
{
    private static async Task Main(string[] args)
    {
        // Mimic the list of available servers
        List<IPEndPoint> ipEndpoints = new List<IPEndPoint>() 
        {
            new IPEndPoint(IPAddress.Loopback, 9001),
            new IPEndPoint(IPAddress.Loopback, 9002)
        };

        var services = new List<Service>();
        foreach (var ipEndpoint in ipEndpoints)
        {
            services.Add(new Service(ipEndpoint));
        }

        var serviceManager = new ServiceManager(services);
        var tcpBalancer = new TcpBalancer(5000, IPAddress.Any, serviceManager, new ProxyFactory(), new TcpListenerFactory());

        var delayProvider = new DelayProvider();
        var healthCheckIntervalMilliseconds = 1000;
        var healthCheckService = new HealthCheckService(serviceManager, new HealthProbe(), delayProvider, healthCheckIntervalMilliseconds);

        var cancellationToken = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => {
            Console.WriteLine("Application shutdown requested.");
            cancellationToken.Cancel();
            e.Cancel = true;
        };

        var tcpTask = tcpBalancer.RunAsync(cancellationToken.Token);
        var healthTask = healthCheckService.RunAsync(cancellationToken.Token);

        await Task.WhenAll(tcpTask, healthTask);
    }
}
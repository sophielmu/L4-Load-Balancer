using L4LoadBalancer;
using L4LoadBalancer.HealthChecks;
using Moq;
using System.Net;

namespace L4LoadBalancer_Tests
{
    public class HealthCheckService_Tests
    {
        private readonly HealthCheckService _sut;
        private readonly Mock<IServiceManager> _serviceManager;
        private readonly Mock<IHealthProbe> _healthProbe;
        private readonly Mock<IDelayProvider> _delayProvider;
        private readonly Service _service;

        public HealthCheckService_Tests()
        {
            _serviceManager = new Mock<IServiceManager>();
            _service = new Service(new IPEndPoint(IPAddress.Loopback, 8080));
            _healthProbe = new Mock<IHealthProbe>();
            _delayProvider = new Mock<IDelayProvider>();
            _sut = new HealthCheckService(_serviceManager.Object, _healthProbe.Object, _delayProvider.Object, 500);

            _delayProvider.Setup(x => x.Delay(It.IsAny<int>(), It.IsAny<CancellationToken>()))
              .Returns(Task.CompletedTask);
        }

        [Fact]
        public async Task RunAsync_Should_Mark_Service_As_Healthy()
        {
            var cancellationToken = new CancellationTokenSource();
            cancellationToken.CancelAfter(10);

            _serviceManager.Setup(x => x.GetServices()).Returns([_service]);

            _healthProbe.Setup(p => p.IsHealthyAsync(_service, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await _sut.RunAsync(cancellationToken.Token);

            Assert.True(_service.IsHealthy());
        }

        [Fact]
        public async Task RunAsync_Should_Mark_Service_As_Unhealthy()
        {
            var cancellationToken = new CancellationTokenSource();
            cancellationToken.CancelAfter(10);

            _serviceManager.Setup(x => x.GetServices()).Returns([_service]);

            _healthProbe.Setup(p => p.IsHealthyAsync(_service, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            await _sut.RunAsync(cancellationToken.Token);

            Assert.False(_service.IsHealthy());
        }


        [Fact]
        public async Task RunAsync_Should_Catch_OperationCanceledException_And_Log_Message()
        {
            _serviceManager.Setup(x => x.GetServices()).Returns([]);
            _delayProvider.Setup(d => d.Delay(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new OperationCanceledException());

            var sw = new StringWriter();
            Console.SetOut(sw);

            using var cts = new CancellationTokenSource();

            await _sut.RunAsync(cts.Token);

            _serviceManager.Verify(x => x.GetServices(), Times.AtLeastOnce());
            Assert.Contains("Stopping HealthCheckService.", sw.ToString());
        }
    }
}

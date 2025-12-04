using L4LoadBalancer;
using Moq;
using System.Net;
using System.Net.Sockets;

namespace L4LoadBalancer_Tests
{
    public class TcpBalancer_Tests
    {
        private readonly Mock<ITcpListener> _listenerMock;
        private readonly Mock<ITcpListenerFactory> _listenerFactoryMock;
        private readonly Mock<IServiceManager> _serviceManagerMock;
        private readonly Mock<IProxyFactory> _proxyFactoryMock;
        private readonly TcpBalancer _sut;

        public TcpBalancer_Tests()
        {
            _listenerMock = new Mock<ITcpListener>();
            _listenerFactoryMock = new Mock<ITcpListenerFactory>();
            _serviceManagerMock = new Mock<IServiceManager>();
            _proxyFactoryMock = new Mock<IProxyFactory>();

            _listenerFactoryMock
                .Setup(f => f.Create(It.IsAny<IPAddress>(), It.IsAny<int>()))
                .Returns(_listenerMock.Object);

            _sut = new TcpBalancer(
                port: 5000,
                localAddress: IPAddress.Loopback,
                serviceManager: _serviceManagerMock.Object,
                proxyFactory: _proxyFactoryMock.Object,
                listenerFactory: _listenerFactoryMock.Object);
        }

        [Fact]
        public async Task RunAsync_Should_Close_Client_When_No_Service_Available()
        {
            var realClient = new TcpClient();

            _listenerMock
                .SetupSequence(l => l.AcceptTcpClientAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(realClient)
                .ThrowsAsync(new OperationCanceledException());

            _serviceManagerMock
                .Setup(s => s.GetNextService())
                .Returns((Service?)null);

            var cts = new CancellationTokenSource();
            cts.CancelAfter(50);

            await _sut.RunAsync(cts.Token);

            _proxyFactoryMock.Verify(
                f => f.CreateProxy(It.IsAny<TcpClient>(), It.IsAny<IPEndPoint>()),
                Times.Never);
        }

        [Fact]
        public async Task RunAsync_Should_Run_And_Create_Proxy_When_Service_Available()
        {
            var client = new TcpClient();

            _listenerMock
                .SetupSequence(l => l.AcceptTcpClientAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(client)
                .ThrowsAsync(new OperationCanceledException());

            var service = new Service(new IPEndPoint(IPAddress.Loopback, 6000));

            _serviceManagerMock
                .Setup(s => s.GetNextService())
                .Returns(service);

            var proxyMock = new Mock<IProxy>();
            proxyMock.Setup(p => p.RunAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _proxyFactoryMock
                .Setup(f => f.CreateProxy(client, service.EndPoint))
                .Returns(proxyMock.Object);

            var cts = new CancellationTokenSource();
            cts.CancelAfter(50);

            await _sut.RunAsync(cts.Token);

            _proxyFactoryMock.Verify(
                f => f.CreateProxy(client, service.EndPoint),
                Times.Once);

            proxyMock.Verify(
                p => p.RunAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task RunAsync_Should_Exit_Cleanly_When_Cancelled()
        {
            _listenerMock
                .Setup(l => l.AcceptTcpClientAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new OperationCanceledException());

            var cts = new CancellationTokenSource();
            cts.Cancel();

            var exception = await Record.ExceptionAsync(() => _sut.RunAsync(cts.Token));

            Assert.Null(exception);
        }
    }
}

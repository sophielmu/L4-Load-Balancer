using L4LoadBalancer;
using System.Net;

namespace L4LoadBalancer_Tests
{
    public class ServiceManager_Tests
    {
        private readonly ServiceManager _sut = new ServiceManager(new List<Service>());

        [Fact]
        public void AddService_Should_Add_Service_To_List()
        {
            var service = new Service(new IPEndPoint(IPAddress.Loopback, 5000));

            _sut.AddService(service);

            var services = _sut.GetServices();
            Assert.Single(services);
            Assert.Equal(service, services[0]);
        }

        [Fact]
        public void RemoveService_Should_Remove_Service_From_List()
        {
            var service = new Service(new IPEndPoint(IPAddress.Loopback, 5000));
            _sut.AddService(service);

            _sut.RemoveService(service);

            var services = _sut.GetServices();
            Assert.Empty(services);
        }

        [Fact]
        public void GetNextService_Should_RoundRobin_Healthy_Services()
        {
            var service1 = new Service(new IPEndPoint(IPAddress.Loopback, 8001));
            var service2 = new Service(new IPEndPoint(IPAddress.Loopback, 8002));
            service1.MarkHealthy();
            service2.MarkHealthy();

            _sut.AddService(service1);
            _sut.AddService(service2);

            var first = _sut.GetNextService();
            var second = _sut.GetNextService();

            Assert.Equal(service1, first);
            Assert.Equal(service2, second);
        }

        [Fact]
        public void GetNextService_Should_Skip_Unhealthy_Services()
        {
            var service1 = new Service(new IPEndPoint(IPAddress.Loopback, 8001));
            var service2 = new Service(new IPEndPoint(IPAddress.Loopback, 8002));
            service1.MarkUnhealthy();
            service2.MarkHealthy();

            _sut.AddService(service1);
            _sut.AddService(service2);

            var next = _sut.GetNextService();

            Assert.Equal(service2, next);
        }

        [Fact]
        public void GetNextService_Should_ReturnNull_WhenNoServices()
        {
            var next = _sut.GetNextService();
            Assert.Null(next);
        }

        [Fact]
        public void GetNextService_Should_ReturnNull_WhenNoHealthyServices()
        {
            var service = new Service(new IPEndPoint(IPAddress.Loopback, 8000));
            service.MarkUnhealthy();
            _sut.AddService(service);

            var next = _sut.GetNextService();
            Assert.Null(next);
        }
    }
}

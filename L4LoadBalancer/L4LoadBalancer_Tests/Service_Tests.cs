using System.Net;
using L4LoadBalancer;

namespace L4LoadBalancer_Tests
{
    public class Service_Tests
    {
        [Fact]
        public void Ctor_Should_Set_EndPoint()
        {
            var endpoint = new IPEndPoint(IPAddress.Loopback, 1234);
            var sut = new Service(endpoint);

            Assert.Equal(endpoint, sut.EndPoint);
        }

        [Fact]
        public void IsHealthy_Should_Default_To_True()
        {
            var sut = new Service(new IPEndPoint(IPAddress.Loopback, 1));

            Assert.True(sut.IsHealthy());
        }

        [Fact]
        public void MarkUnhealthy_Should_Set_IsHealthy_To_False()
        {
            var sut = new Service(new IPEndPoint(IPAddress.Loopback, 2));

            sut.MarkUnhealthy();

            Assert.False(sut.IsHealthy());
        }

        [Fact]
        public void MarkHealthy_Should_Set_IsHealthy_To_True()
        {
            var sut = new Service(new IPEndPoint(IPAddress.Loopback, 3));

            sut.MarkUnhealthy();
            Assert.False(sut.IsHealthy());

            sut.MarkHealthy();
            Assert.True(sut.IsHealthy());
        }
    }
}

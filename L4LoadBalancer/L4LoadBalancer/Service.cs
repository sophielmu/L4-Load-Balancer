using System.Net;

namespace L4LoadBalancer
{
    public class Service
    {
        private readonly IPEndPoint _endpoint;
        private bool _isHealthy = true;
        private readonly Lock _lock = new Lock();
        public Service(IPEndPoint endpoint)
        {
            _endpoint = endpoint;
        }

        public IPEndPoint EndPoint => _endpoint;

        public void MarkHealthy()
        {
            lock (_lock) { _isHealthy = false; }
        }

        public void MarkUnhealthy()
        {
            lock (_lock) { _isHealthy = false; }
        }

        public bool IsHealthy() 
        { 
            lock (_lock) 
            { 
                return _isHealthy; 
            } 
        }
    }
}

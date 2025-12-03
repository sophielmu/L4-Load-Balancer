
namespace L4LoadBalancer
{
    /// <summary>
    /// Responsible for managing the list of services and returning the next available one.
    /// </summary>
    public class ServiceManager : IServiceManager
    {
        private readonly List<Service> _service = new List<Service>();
        private readonly Lock _lock = new Lock();
        private int _position = -1;

        /// <summary>
        /// Get next healthy service to route traffic to, using round-robin approach.
        /// </summary>
        /// <returns></returns>
        public Service? GetNextService()
        {
            lock (_lock)
            {
                if (_service.Count == 0)
                {
                    return null;
                }

                for (int i = 0; i < _service.Count; i++)
                {
                    _position = (_position + 1) % _service.Count;

                    if (_service[_position].IsHealthy())
                    {
                        return _service[_position];
                    }
                }
                return null;
            }
        }

        public void AddService(Service backend)
        {
            lock (_lock)
            {
                _service.Add(backend);
            }
        }

        public void RemoveService(Service backend) 
        {
            lock (_lock)
            {
                _service.Remove(backend);
            }
        }

        public IReadOnlyList<Service> GetServices()
        {
            lock (_lock)
            {
                return _service;
            }
        }
    }
}

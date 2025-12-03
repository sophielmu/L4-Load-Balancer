namespace L4LoadBalancer
{
    /// <summary>
    /// Responsible for managing the list of services and returning the next available one.
    /// </summary>
    public class ServiceManager : IServiceManager
    {
        private readonly List<Service> _services = new();
        private readonly Lock _lock = new Lock();
        private int _position = -1;

        public ServiceManager(List<Service> services)
        {
            _services = services;
        }

        /// <summary>
        /// Get next healthy service to route traffic to, using round-robin approach.
        /// </summary>
        /// <returns></returns>
        public Service? GetNextService()
        {
            lock (_lock)
            {
                if (_services.Count == 0)
                {
                    return null;
                }

                for (int i = 0; i < _services.Count; i++)
                {
                    _position = (_position + 1) % _services.Count;

                    if (_services[_position].IsHealthy())
                    {
                        return _services[_position];
                    }
                }
                return null;
            }
        }

        public void AddService(Service backend)
        {
            lock (_lock)
            {
                _services.Add(backend);
            }
        }

        public void RemoveService(Service backend) 
        {
            lock (_lock)
            {
                _services.Remove(backend);
            }
        }

        public IReadOnlyList<Service> GetServices()
        {
            lock (_lock)
            {
                return _services.ToArray();
            }
        }
    }
}

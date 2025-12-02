namespace L4LoadBalancer
{
    public interface IServiceManager
    {
        Service? GetNextService();
        void AddService(Service backend);
        void RemoveService(Service backend);
        IReadOnlyList<Service> GetServices();
    }
}

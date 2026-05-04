using DS0.Models;

namespace DS0.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Cargo> Cargos { get; }
        IRepository<CargoTipe> CargoTipes { get; }
        IRepository<Client> Clients { get; }
        IRepository<Courier> Couriers { get; }
        IRepository<Departure> Departures { get; }
        IRepository<Manager> Managers { get; }
        IRepository<Order> Orders { get; }
        IRepository<Rate> Rates { get; }
        IRepository<Transport> Transports { get; }
        IRepository<TransportTipe> TransportTipes { get; }

        Task<int> SaveChangesAsync();
    }
}
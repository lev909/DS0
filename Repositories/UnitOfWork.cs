using DS0.Data;
using DS0.Models;
using DS0.Repositories;

namespace DS0.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DsDbContext _context;
        private bool _disposed = false;

        public UnitOfWork()
        {
            _context = new DsDbContext();
        }

        public IRepository<Cargo> Cargos => new Repository<Cargo>(_context);
        public IRepository<CargoTipe> CargoTipes => new Repository<CargoTipe>(_context);
        public IRepository<Client> Clients => new Repository<Client>(_context);
        public IRepository<Courier> Couriers => new Repository<Courier>(_context);
        public IRepository<Departure> Departures => new Repository<Departure>(_context);
        public IRepository<Manager> Managers => new Repository<Manager>(_context);
        public IRepository<Order> Orders => new Repository<Order>(_context);
        public IRepository<Rate> Rates => new Repository<Rate>(_context);
        public IRepository<Transport> Transports => new Repository<Transport>(_context);
        public IRepository<TransportTipe> TransportTipes => new Repository<TransportTipe>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _context.Dispose();
            }
            _disposed = true;
        }
    }
}
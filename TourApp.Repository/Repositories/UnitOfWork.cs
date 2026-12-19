using TourApp.Repository.Data;
using TourApp.Repository.Interfaces;

namespace TourApp.Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public ITourRepository Tours { get; }

        public IBookingRepository Bookings { get; }

        public IUserRepository Users { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Tours = new TourRepository(context);
            Bookings = new BookingRepository(context);
            Users = new UserRepository(context);
        }

        public void Dispose() => _context.Dispose();

        public int SaveChanges()
        {
            try
            {
                return _context.SaveChanges();
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }
    }
}

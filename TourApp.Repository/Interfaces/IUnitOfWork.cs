namespace TourApp.Repository.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ITourRepository Tours { get; }
        IBookingRepository Bookings { get; }
        IUserRepository Users { get; }
        int SaveChanges();
    }
}

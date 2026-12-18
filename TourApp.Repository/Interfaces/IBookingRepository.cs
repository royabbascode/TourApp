using TourApp.Domain.Entities;
using TourApp.Domain.Enums;

namespace TourApp.Repository.Interfaces
{
    public interface IBookingRepository : IBaseRepository<Booking>
    {
        List<Booking> GetByTour(int tourId);
        List<Booking> SearchByCustomerName(string customerName);
        List<Booking> Filter(BookingStatus? status, DateTime? fromDate, DateTime? toDate, bool ascending);
        int GetActiveSeatCount(int tourId, int? excludeBookingId = null);
        List<Booking> GetTrackedByTour(int tourId);
        int GetActiveBookingCount(int tourId);
        bool ExistsActive(int userId, int tourId, string customerName, int? excludeBookingId = null);
        List<Booking> GetByUser(int userId, BookingStatus? status = null);
    }
}

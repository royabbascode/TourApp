using TourApp.Domain.Entities;

namespace TourApp.Service.Interfaces
{
    public interface IBookingService
    {
        Booking Create(int tourId, int userId, string customerName, int seatCount);
        List<Booking> GetAll();
        Booking GetById(int id);
        bool CancelBooking(int bookingId, int currentUserId);
        void Delete(int bookingId, int currentUserId);
        List<Booking> GetBookingsByTour(int tourId);
        List<Booking> SearchBookings(string? customerName);
    }
}

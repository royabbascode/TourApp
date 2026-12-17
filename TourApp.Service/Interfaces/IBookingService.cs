using TourApp.Domain.Entities;

namespace TourApp.Service.Interfaces
{
    public interface IBookingService
    {
        Booking Create(int tourId, int userId, string customerName, int seatCount);
        List<Booking> GetAll();
        Booking GetById(int id);
        bool CancelBooking(int bookingId, int currentUserId);
    }
}

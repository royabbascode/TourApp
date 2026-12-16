using TourApp.Domain.Entities;
using TourApp.Domain.Models;

namespace TourApp.Service.Interfaces
{
    public interface ITourService
    {
        Tour Create(string name, string destination, DateTime startDate, decimal price, int capacity);
        List<Tour> GetAll();
        Tour GetById(int id);
        bool Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity);
        int GetActiveBookingCount(int tourId);
        int Delete(int id);
        List<Tour> Search(string? keyword);
        List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? fromDate, DateTime? toDate, bool ascending);
        int GetAvailableSeats(int tourId);
        List<TourSeatSummary> GetMostBooked(int topCount);
        List<BookableTour> GetBookable();
    }
}

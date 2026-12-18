using TourApp.Domain.Entities;
using TourApp.Domain.Models;

namespace TourApp.Repository.Interfaces
{
    public interface ITourRepository : IBaseRepository<Tour>
    {
        List<Tour> Search(string keyword);
        List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice,
            DateTime? fromDate, DateTime? toDate, bool ascending);
        List<TourSeatSummary> GetMostBooked(int topCount);
        bool ExistsDuplicate(string name, string destination, DateTime startDate,
                     decimal price, int capacity, int? excludeId = null);
        List<BookableTour> GetBookable(DateTime today);
    }
}

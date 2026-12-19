using Microsoft.EntityFrameworkCore;
using TourApp.Domain.Entities;
using TourApp.Domain.Enums;
using TourApp.Domain.Models;
using TourApp.Repository.Data;
using TourApp.Repository.Interfaces;

namespace TourApp.Repository.Repositories
{
    public class TourRepository : BaseRepository<Tour>, ITourRepository
    {
        public TourRepository(AppDbContext context) : base(context) { } 
        public List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? fromDate, DateTime? toDate, bool ascending)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            if(!string.IsNullOrWhiteSpace(destination))
                query = query.Where(t => t.Destination == destination);

            if(minPrice.HasValue)
                query = query.Where(t => t.Price >= minPrice.Value);

            if(maxPrice.HasValue)
                query = query.Where(t => t.Price <= maxPrice.Value);

            if(fromDate.HasValue)
                query = query.Where(t => t.StartDate >= fromDate.Value);

            if(toDate.HasValue)
                query = query.Where(t => t.StartDate <= toDate.Value);

            query = ascending ? query.OrderBy(t => t.Price) : query.OrderByDescending(t => t.Price);

            return query.ToList();
        }

        public List<TourSeatSummary> GetMostBooked(int topCount)
        {
            var rows = _context.Bookings.Where(b => b.Status == BookingStatus.Active)
                .GroupBy(b => new { b.TourId, b.Tour.Name, b.Tour.Capacity })
                .Select(g => new { g.Key.Name, g.Key.Capacity, TotalSeats = g.Sum(b => b.SeatCount) })
                .OrderByDescending(x => x.TotalSeats)
                .ThenBy(x => x.Name)
                .Take(topCount)
                .ToList();

            return rows.Select(x => new TourSeatSummary(x.Name, x.TotalSeats, x.Capacity)).ToList();
        }

        public List<Tour> Search(string keyword) => _dbSet.AsNoTracking()
            .Where(t => t.Name.Contains(keyword) || t.Destination.Contains(keyword)).ToList();

        public bool ExistsDuplicate(string name, string destination, DateTime startDate,
                            decimal price, int capacity, int? excludeId = null) => _dbSet.Any(t => t.Name == name
                 && t.Destination == destination
                 && t.StartDate == startDate
                 && t.Price == price
                 && t.Capacity == capacity
                 && (excludeId == null || t.Id != excludeId));

        public List<BookableTour> GetBookable(DateTime today) => _dbSet.AsNoTracking()
            .Where(t => t.StartDate >= today && t.Capacity > t.Bookings.Where(b => b.Status == BookingStatus.Active)
            .Sum(b => b.SeatCount)).OrderBy(t => t.StartDate)
            .Select(t => new BookableTour(
                t.Id, t.Name, t.Destination, t.StartDate, t.Price,
                t.Capacity - t.Bookings.Where(b => b.Status == BookingStatus.Active)
                                       .Sum(b => b.SeatCount))).ToList();
    } 
}

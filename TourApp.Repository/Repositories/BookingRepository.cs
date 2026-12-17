using Microsoft.EntityFrameworkCore;
using TourApp.Domain.Entities;
using TourApp.Domain.Enums;
using TourApp.Repository.Data;
using TourApp.Repository.Interfaces;

namespace TourApp.Repository.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context) { }
        public List<Booking> Filter(BookingStatus? status, DateTime? fromDate, DateTime? toDate, bool ascending)
        {
            var query = _dbSet.AsNoTracking().Include(b => b.Tour).AsQueryable();

            var effectiveStatus = status ?? BookingStatus.Active;
            query = query.Where(b => b.Status == effectiveStatus);

            if (fromDate.HasValue)
            {
                var from = fromDate.Value.Date;
                query = query.Where(b => b.CreatedAt >= from);
            }

            if(toDate.HasValue)
            {
                var toExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(b => b.CreatedAt < toExclusive);
            }

            query = ascending ? query.OrderBy(b => b.SeatCount) : query.OrderByDescending(b => b.SeatCount);

            return query.ToList();
        }

        public int GetActiveSeatCount(int tourId, int? excludeBookingId = null) => _dbSet
            .Where(b => b.TourId == tourId && b.Status == BookingStatus.Active
            && (excludeBookingId == null || b.Id != excludeBookingId))
            .Sum(b => b.SeatCount);

        public List<Booking> GetByTour(int tourId) => _dbSet.AsNoTracking()
            .Include(b => b.Tour).Where(b => b.TourId == tourId).ToList();

        public List<Booking> SearchByCustomerName(string customerName) => _dbSet.AsNoTracking()
              .Include(b => b.Tour).Where(b => b.Status == BookingStatus.Active
                       && b.CustomerName.Contains(customerName)).ToList();

        public List<Booking> GetTrackedByTour(int tourId) => _dbSet.Where(b => b.TourId == tourId).ToList();

        public int GetActiveBookingCount(int tourId) => _dbSet.Count(b => b.TourId == tourId && b.Status == BookingStatus.Active);

        public bool ExistsActive(int userId, int tourId, string customerName, int? excludeBookingId = null) =>
            _dbSet.Any(b => b.UserId == userId
                         && b.TourId == tourId
                         && b.CustomerName == customerName
                         && b.Status == BookingStatus.Active
                         && (excludeBookingId == null || b.Id != excludeBookingId));

        public override List<Booking> GetAll() => _dbSet.AsNoTracking().Include(b => b.Tour).ToList();

        public override Booking? GetById(int id) => _dbSet.Include(b => b.Tour).FirstOrDefault(b => b.Id == id);
    }
}

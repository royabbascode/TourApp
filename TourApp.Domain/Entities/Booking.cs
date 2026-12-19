using TourApp.Domain.Enums;
using TourApp.Domain.Common;

namespace TourApp.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public Tour Tour { get; set; } = null!;
        public string CustomerName { get; set; } = string.Empty;
        public int SeatCount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Active;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<BookingSeatLine> SeatLines { get; set; } = new List<BookingSeatLine>();
        public decimal TotalPrice => SeatLines.Sum(l => l.SeatCount * l.PricePerSeat);
    }
}

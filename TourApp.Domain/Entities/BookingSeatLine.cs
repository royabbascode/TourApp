namespace TourApp.Domain.Entities
{
    public class BookingSeatLine
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
        public int SeatCount { get; set; }
        public decimal PricePerSeat { get; set; }
    }
}

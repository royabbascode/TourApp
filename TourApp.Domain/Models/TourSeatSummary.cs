namespace TourApp.Domain.Models
{
    public record TourSeatSummary(string TourName, int TotalSeats, int Capacity)
    {
        public double OccupancyPercent => Math.Round(TotalSeats * 100.0 / Capacity, 1);
    }
}

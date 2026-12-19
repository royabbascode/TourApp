namespace TourApp.Domain.Models
{
    public record BookableTour(int Id, string Name, string Destination,
                               DateTime StartDate, decimal Price, int AvailableSeats);
}

using TourApp.Domain.Entities;

namespace TourApp.Service.Interfaces
{
    public interface ITourService
    {
        Tour Create(string name, string destination, DateTime startDate, decimal price, int capacity);
    }
}

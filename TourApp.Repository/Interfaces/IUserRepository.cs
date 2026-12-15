using TourApp.Domain.Entities;

namespace TourApp.Repository.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User? GetByEmail(string email);
        bool ExsitsByEmail(string email);
    }
}

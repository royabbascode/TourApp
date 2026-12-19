using TourApp.Domain.Entities;

namespace TourApp.Service.Interfaces
{
    public interface IAuthService
    {
        User Register(string fullName, string email, string password, string confirmPassword);
        User Login(string email, string password);
    }
}

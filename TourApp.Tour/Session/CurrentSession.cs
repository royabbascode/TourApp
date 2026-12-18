using TourApp.Domain.Entities;

namespace TourApp.Tour.Session
{
    public class CurrentSession
    {
        public User? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public int UserId => CurrentUser!.Id;

        public void Login(User user)
        {
            CurrentUser = user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}

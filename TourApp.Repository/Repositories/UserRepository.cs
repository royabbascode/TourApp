using Microsoft.EntityFrameworkCore;
using TourApp.Domain.Entities;
using TourApp.Repository.Data;
using TourApp.Repository.Interfaces;

namespace TourApp.Repository.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }
        public bool ExsitsByEmail(string email) => _dbSet.Any(u => u.Email == email);

        public User? GetByEmail(string email) => _dbSet.AsNoTracking().FirstOrDefault(u => u.Email == email);
    }
}

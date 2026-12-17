using Microsoft.EntityFrameworkCore;
using TourApp.Domain.Common;
using TourApp.Repository.Data;
using TourApp.Repository.Interfaces;

namespace TourApp.Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public void Create(T entity) => _dbSet.Add(entity);

        public void Delete(T entity)
        {
            entity.IsDeleted = true;
            _dbSet.Update(entity);
        }

        public virtual List<T> GetAll() => _dbSet.AsNoTracking().ToList();

        public virtual T? GetById(int id) => _dbSet.FirstOrDefault(e => e.Id == id);

        public void Update(T entity) => _dbSet.Update(entity);
    }
}

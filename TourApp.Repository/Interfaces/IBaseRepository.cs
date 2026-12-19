using TourApp.Domain.Common;

namespace TourApp.Repository.Interfaces
{
    public interface IBaseRepository<T> where T: BaseEntity
    {
        void Create(T entity);
        List<T> GetAll();
        T? GetById(int id);
        void Update(T entity);
        void Delete(T entity);
    }
}

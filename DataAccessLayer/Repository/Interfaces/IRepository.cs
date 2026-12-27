using System.Linq.Expressions;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> Get(int id);
        Task<T> GetByPredicate(Expression<Func<T, bool>> match);
        Task<IEnumerable<T>> GetAll();
        IEnumerable<T> GetAll(int pageNumber, int pageSize);
        IQueryable<T> GetAllByPredicate(Expression<Func<T, bool>> match);
        Task<T> Add(T entity);
        T Update(T entity);
        T Delete(T entity);
    }
}
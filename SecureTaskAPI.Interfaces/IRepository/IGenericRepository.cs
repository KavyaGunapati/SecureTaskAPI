using System.Linq.Expressions;

namespace SecureTaskAPI.Interfaces.IRepository
{

    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task FindAsync(Expression<Func<T, bool>> predicate);
        Task DeleteAsync(int id);
    }
}

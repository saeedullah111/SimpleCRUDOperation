using System.Linq.Expressions;

namespace SimpleCRUDOperation.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();                // Get all
        T Get(Expression<Func<T, bool>> filter);           // Get single by condition
        Task<T> GetAsync(Expression<Func<T, bool>> filter);// Async version

        Task AddAsync(T entity);                           // Add
        void Update(T entity);                             // Update
        void Remove(T entity);                             // Delete
    }
}

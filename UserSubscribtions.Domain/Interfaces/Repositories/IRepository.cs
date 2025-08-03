using System.Linq.Expressions;
using UserSubscribtions.Domain.Models;

namespace UserSubscribtions.Domain.Interfaces.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);

    Task<IEnumerable<T>> GetAllAsync();

    Task<IEnumerable<T>> FilterAsync(Expression<Func<T, bool>> expression);

    Task<bool> AnyAsync(Expression<Func<T, bool>> expression);

    Task<T> AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);

    Task DeleteByIdAsync(int id);

    Task CommitAsync();
}

using Project.Domain.Models;
using Project.Infrastructure.Models;

namespace Project.Infrastructure.Interfaces;

public interface IRepository<T, TDomain> where T : BaseEntity<TDomain>, new()
    where TDomain : DomainDto
{
    Task<TDomain?> GetByIdAsync(string id);

    Task<IEnumerable<TDomain>> GetAllAsync();

    Task<TDomain> AddAsync(TDomain domain);

    Task UpdateAsync(TDomain domain);

    Task DeleteByIdAsync(string id);
}

using UserSubscribtions.Domain.Models;

namespace UserSubscribtions.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<IEnumerable<int>> GetSubscribersIdByTypeAsync(string type, int[] userIds);
}

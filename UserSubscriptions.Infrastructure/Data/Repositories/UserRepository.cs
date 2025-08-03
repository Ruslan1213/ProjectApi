using Microsoft.EntityFrameworkCore;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;

namespace UserSubscriptions.Infrastructure.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ProjectDbContext context) : base(context)
    { }

    public async Task<IEnumerable<int>> GetSubscribersIdByTypeAsync(string type, int[] userIds)
    {
        return await _dbSet
                .Include(u => u.Subscription)
                .Where(u => u.Subscription != null &&
                    userIds.Contains(u.Id) &&
                    u.Subscription.Type == type)
                .Select(u => u.Id)
                .ToListAsync();
    }
}

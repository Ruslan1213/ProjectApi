using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Project.Domain.Models;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Infrastructure.Data.Repositories;

public class AccountSettingsRepository : Repository<AccountSetting, AccountSettingDto>, IAccountSettingsRepository
{
    public AccountSettingsRepository(IMongoDatabase database) : base(database) { }

    public async Task<IEnumerable<int>> GetIdsAsync()
    {
        var count = await _projectCollection.EstimatedDocumentCountAsync();

        if (count == 0)
        {
            return Enumerable.Empty<int>();
        }

        return await _projectCollection
            .AsQueryable()
            .OfType<AccountSetting>()
            .Select(x => x.UserId)
            .ToListAsync();
    }
}

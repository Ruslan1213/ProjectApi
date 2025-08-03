using Project.Domain.Models;
using Project.Infrastructure.Models;

namespace Project.Infrastructure.Interfaces
{
    public interface IAccountSettingsRepository : IRepository<AccountSetting, AccountSettingDto>
    {
        Task<IEnumerable<int>> GetIdsAsync();
    }
}

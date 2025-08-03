
namespace Project.Infrastructure.Interfaces;

public interface IUserApiClient
{
    Task<List<int>> GetSuperUserIdsAsync(int[] ids);
    Task<bool> IsUserExistAsync(int id);
}

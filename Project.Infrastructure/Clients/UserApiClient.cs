using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Settings;
using System.Net.Http.Json;

namespace Project.Infrastructure.Clients;

public class UserApiClient : IUserApiClient
{
    private readonly HttpClient _httpClient;

    public UserApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> IsUserExistAsync(int id)
    {
        var path = string.Format(UserApiSettings.UserApiPath.UserExistPath, id);
        using var response = await _httpClient.GetAsync(path);

        return await response.Content.ReadFromJsonAsync<bool>();
    }

    public async Task<List<int>> GetSuperUserIdsAsync(int[] ids)
    {
        var query = string.Join("&", ids.Select(id => $"userIds={id}"));
        var url = $"{UserApiSettings.UserApiPath.SuperSubscriptionsPath}?{query}";

        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var superUserIds = await response.Content.ReadFromJsonAsync<List<int>>();
        return superUserIds ?? new List<int>();
    }

}

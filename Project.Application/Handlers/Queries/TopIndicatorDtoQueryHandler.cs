using Common.Mediator.Interfaces;
using Project.Application.Models.Queries;
using Project.Infrastructure.Interfaces;

namespace Project.Application.Handlers.Queries;

public class TopIndicatorDtoQueryHandler : IQueryHandler<TopIndicatorQuery, IEnumerable<TopIndicatorQueryResult>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IAccountSettingsRepository _accountSettingsRepository;
    private readonly IUserApiClient _userApiClient;

    public TopIndicatorDtoQueryHandler(
        IProjectRepository projectRepository,
        IUserApiClient userApiClient,
        IAccountSettingsRepository accountSettingsRepository)
    {
        _projectRepository = projectRepository;
        _userApiClient = userApiClient;
        _accountSettingsRepository = accountSettingsRepository;
    }

    public async Task<IEnumerable<TopIndicatorQueryResult>> HandleAsync(TopIndicatorQuery query,
        CancellationToken cancellationToken = default)
    {
        var userAccountsIds = await _accountSettingsRepository.GetIdsAsync();
        var userProjectsIds = await _projectRepository.GetIdsAsync();
        var result = await _userApiClient.GetSuperUserIdsAsync(
            userAccountsIds
            .Union(userProjectsIds)
            .Distinct()
            .ToArray());
        var indicators = await _projectRepository.GetTopIndicatorsAsync([.. result]);

        return indicators
            .Select(x => new TopIndicatorQueryResult(x.Name, x.Count));
    }
}

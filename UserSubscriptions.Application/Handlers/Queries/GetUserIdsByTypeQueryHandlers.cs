using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscriptions.Application.Models.Queries;

namespace UserSubscriptions.Application.Handlers.Queries;

public class GetUserIdsByTypeQueryHandlers : IQueryHandler<GetUserIdsByTypeQuery, int[]>
{
    private readonly IUserRepository userRespoitory;

    public GetUserIdsByTypeQueryHandlers(IUserRepository userRespoitory)
    {
        this.userRespoitory = userRespoitory;
    }

    public async Task<int[]> HandleAsync(GetUserIdsByTypeQuery query, CancellationToken cancellationToken = default)
    {
        var result = await userRespoitory.GetSubscribersIdByTypeAsync(query.Type, query.UserIds);

        return result.ToArray();
    }
}

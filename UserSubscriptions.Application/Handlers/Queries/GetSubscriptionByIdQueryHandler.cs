using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscriptions.Application.Models.Commands;
using UserSubscriptions.Application.Models.Queries;

namespace UserSubscriptions.Application.Handlers.Queries;

public class GetSubscriptionByIdQueryHandler : IQueryHandler<GetSubscriptionByIdQuery, SubscriptionDto?>
{
    private readonly IRepository<Subscription> _subscriptionRepository;

    public GetSubscriptionByIdQueryHandler(IRepository<Subscription> subscriptionRepository)
    {
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<SubscriptionDto?> HandleAsync(GetSubscriptionByIdQuery query, CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(query.Id);

        return subscription == null ? null :
            new SubscriptionDto(
                subscription.Id,
                subscription.Type,
                subscription.StartDate,
                subscription.EndDate);
    }
}

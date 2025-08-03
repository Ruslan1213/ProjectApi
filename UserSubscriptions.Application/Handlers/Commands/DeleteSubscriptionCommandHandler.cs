using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;

namespace UserSubscriptions.Application.Models.Commands;

public class DeleteSubscriptionCommandHandler : ICommandHandler<DeleteSubscriptionCommand, bool>
{
    private readonly IRepository<Subscription> _subscriptionRepository;

    public DeleteSubscriptionCommandHandler(IRepository<Subscription> subscriptionRepository)
    {
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<bool> HandleAsync(DeleteSubscriptionCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _subscriptionRepository.AnyAsync(u => u.Id == command.Id);

        if (!result)
        {
            return result;
        }

        await _subscriptionRepository.DeleteByIdAsync(command.Id);
        await _subscriptionRepository.CommitAsync();

        return result;
    }
}
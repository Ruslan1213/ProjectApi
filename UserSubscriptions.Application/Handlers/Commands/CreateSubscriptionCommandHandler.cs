using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscribtions.Domain.Validators;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Handlers.Commands;

public class CreateSubscriptionCommandHandler : ICommandHandler<CreateSubscriptionCommand, CreateSubscriptionDto>
{
    private readonly IRepository<Subscription> _subscriptionRepository;

    public CreateSubscriptionCommandHandler(IRepository<Subscription> subscriptionRepository)
    {
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<CreateSubscriptionDto> HandleAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken = default)
    {
        var susbscription = new Subscription
        {
            Type = command.Type,
            StartDate = command.StartDate,
            EndDate = command.EndDate,
        };

        var isUserValid = SubscriptionValidator.IsSubscriptionValid(susbscription);

        if (!isUserValid)
        {
            throw new ApplicationValidationException("User is not valid");
        }

        var result = await _subscriptionRepository.AddAsync(susbscription);
        await _subscriptionRepository.CommitAsync();

        return new CreateSubscriptionDto(result.Id);
    }
}

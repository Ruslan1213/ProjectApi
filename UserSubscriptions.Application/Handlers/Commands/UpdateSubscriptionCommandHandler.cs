using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscribtions.Domain.Validators;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Handlers.Commands
{
    public class UpdateSubscriptionCommandHandler : ICommandHandler<UpdateSubscriptionCommand, SubscriptionDto>
    {
        private readonly IRepository<Subscription> _subscriptionRepository;

        public UpdateSubscriptionCommandHandler(IRepository<Subscription> subscriptionRepository)
        {
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<SubscriptionDto> HandleAsync(UpdateSubscriptionCommand command, CancellationToken cancellationToken = default)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(command.Id) ??
            throw new NotFoundException($"Subscription with ID {command.Id} not found.");

            var userUpateCommand = new UpdateSubscriptionCommand(subscription.Id,
                subscription.Type,
                subscription.StartDate,
                subscription.EndDate);

            var result = new SubscriptionDto(subscription.Id,
                subscription.Type,
                subscription.StartDate,
                subscription.EndDate);

            if (userUpateCommand == command)
            {
                return result;
            }

            subscription.Type = command.Type;
            subscription.StartDate = command.StartDate;
            subscription.EndDate = command.EndDate;

            if (!SubscriptionValidator.IsSubscriptionValid(subscription))
            {
                throw new ApplicationValidationException($"User with ID {command.Id} not valid.");
            }

            _subscriptionRepository.Update(subscription);
            await _subscriptionRepository.CommitAsync();

            return new SubscriptionDto(
                subscription.Id,
                subscription.Type,
                subscription.StartDate,
                subscription.EndDate);
        }
    }
}

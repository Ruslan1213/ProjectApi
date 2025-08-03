using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscribtions.Domain.Validators;
using UserSubscriptions.Application.Extensions;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Handlers.Commands;

public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, UserDto>
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Subscription> _subscriptionRepository;

    public UpdateUserCommandHandler(IRepository<User> userRepository, IRepository<Subscription> subscriptionRepository)
    {
        _userRepository = userRepository;
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<UserDto> HandleAsync(UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        var isSubscriptionExist = await _subscriptionRepository.AnyAsync(x => x.Id == command.SubscriptionId);

        if (!isSubscriptionExist)
        {
            throw new NotFoundException($"Subscription id - {command.SubscriptionId} not found");
        }

        var user = await _userRepository.GetByIdAsync(command.Id) ??
            throw new NotFoundException($"User with ID {command.Id} not found.");

        var userUpateCommand = user.ToUpdateCommand();
        var result = new UserDto(user.Id, user.Name, user.Email, user.SubscriptionId);

        if (userUpateCommand == command)
        {
            return result;
        }

        user = command.UpdateUserFromCommand(user);

        if (!UserValidator.IsUserValid(user))
        {
            throw new ApplicationValidationException($"User with ID {command.Id} not valid.");
        }
        _userRepository.Update(user);
        await _userRepository.CommitAsync();

        return new UserDto(user.Id, user.Name, user.Email, user.SubscriptionId);
    }
}

using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscribtions.Domain.Validators;
using UserSubscriptions.Application.Extensions;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Handlers.Commands;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, CreateUserDto>
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Subscription> _subscriptionRepository;

    public CreateUserCommandHandler(IRepository<User> userRepository, IRepository<Subscription> subscriptionRepository)
    {
        _userRepository = userRepository;
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<CreateUserDto> HandleAsync(CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var isSubscriptionExist = await _subscriptionRepository.AnyAsync(x => x.Id == command.Subscription);

        if (!isSubscriptionExist)
        {
            throw new NotFoundException($"Subscription id - {command.Subscription} not found");
        }

        var user = command.ToDomainModel();
        var isUserValid = UserValidator.IsUserValid(user);

        if (!isUserValid)
        {
            throw new ApplicationValidationException("User is not valid");
        }

        var result = await _userRepository.AddAsync(user);
        await _userRepository.CommitAsync();

        return new CreateUserDto(result.Id);
    }
}

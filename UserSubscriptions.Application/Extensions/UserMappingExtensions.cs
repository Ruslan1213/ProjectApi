using UserSubscribtions.Domain.Models;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Extensions;

public static class UserMappingExtensions
{
    public static User ToDomainModel(this CreateUserCommand command)
    {
        return new User
        {
            Name = command.Name,
            Email = command.Email,
            SubscriptionId = command.Subscription
        };
    }
    public static CreateUserDto ToCreatedDto(this User user)
    {
        return new CreateUserDto(user.Id);
    }

    public static UserDto ToDto(this User user)
    {
        return new UserDto(user.Id, user.Name, user.Email, user.SubscriptionId);
    }

    public static User UpdateUserFromCommand(this UpdateUserCommand command, User userToUpdate)
    {
        userToUpdate.Id = command.Id;
        userToUpdate.Name = command.Name;
        userToUpdate.Email = command.Email;
        userToUpdate.SubscriptionId = command.SubscriptionId;

        return userToUpdate;
    }

    public static UpdateUserCommand ToUpdateCommand(this User user)
    {
        return new UpdateUserCommand(user.Id, user.Name, user.Email, user.SubscriptionId);
    }
}

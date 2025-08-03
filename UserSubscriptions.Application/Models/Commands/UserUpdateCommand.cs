using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Commands;

public record UpdateUserCommand(int Id, string Name, string Email, int? SubscriptionId) : ICommand<UserDto>;

public record UserDto(int Id, string Name, string Email, int? SubscriptionId);
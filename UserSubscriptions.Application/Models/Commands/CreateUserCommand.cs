using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Commands;

public record CreateUserCommand(string Name, string Email, int? Subscription) : ICommand<CreateUserDto>;

public record CreateUserDto(int Id);

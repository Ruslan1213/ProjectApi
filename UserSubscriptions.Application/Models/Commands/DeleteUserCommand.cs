using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Commands;

public record DeleteUserCommand(int Id) : ICommand<bool>;

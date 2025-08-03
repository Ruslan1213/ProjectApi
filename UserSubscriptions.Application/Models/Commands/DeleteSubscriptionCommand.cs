using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Commands;

public record DeleteSubscriptionCommand(int Id) : ICommand<bool>;

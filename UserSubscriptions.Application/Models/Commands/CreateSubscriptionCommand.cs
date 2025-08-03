using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Commands;

public record CreateSubscriptionCommand(string Type, DateTime StartDate, DateTime EndDate) : ICommand<CreateSubscriptionDto>;

public record CreateSubscriptionDto(int Id);

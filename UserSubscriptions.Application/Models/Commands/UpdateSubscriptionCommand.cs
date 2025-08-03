using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Commands;

public record UpdateSubscriptionCommand(int Id, string Type, DateTime StartDate, DateTime EndDate) : ICommand<SubscriptionDto>;

public record SubscriptionDto(int Id, string Type, DateTime StartDate, DateTime EndDate);

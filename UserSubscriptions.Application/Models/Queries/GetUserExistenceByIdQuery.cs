using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Queries;

public record GetUserExistenceByIdQuery(int UserId) : IQuery<bool>;

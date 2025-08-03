using Common.Mediator.Interfaces;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Models.Queries;

public record GetUserByIdQuery(int UserId) : IQuery<UserDto?>;

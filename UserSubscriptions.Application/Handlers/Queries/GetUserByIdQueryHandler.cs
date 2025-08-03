using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscriptions.Application.Extensions;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Models.Queries;

public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IRepository<User> _userRepository;

    public GetUserByIdQueryHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> HandleAsync(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(query.UserId);

        return user == null ? null : user.ToDto();
    }
}

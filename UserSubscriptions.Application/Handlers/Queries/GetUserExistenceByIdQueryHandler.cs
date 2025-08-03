using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscriptions.Application.Models.Queries;

namespace UserSubscriptions.Application.Handlers.Queries
{
    public class GetUserExistenceByIdQueryHandler : IQueryHandler<GetUserExistenceByIdQuery, bool>
    {
        private readonly IRepository<User> _userRepository;

        public GetUserExistenceByIdQueryHandler(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> HandleAsync(GetUserExistenceByIdQuery query, CancellationToken cancellationToken = default)
        {
            return await _userRepository.AnyAsync(x => x.Id == query.UserId);
        }
    }
}

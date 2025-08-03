using Common.Exceprions;
using Common.Mediator.Interfaces;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscriptions.Application.Models.Commands;

namespace UserSubscriptions.Application.Models.Commands;

public class DeleteUserCommandHandler : ICommandHandler<DeleteUserCommand, bool>
{
    private readonly IRepository<User> _userRepository;

    public DeleteUserCommandHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> HandleAsync(DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _userRepository.AnyAsync(u => u.Id == command.Id)
            .ContinueWith(async exists =>
            {
                if (!await exists)
                {
                    throw new NotFoundException($"User with ID {command.Id} not found.");
                }

                await _userRepository.DeleteByIdAsync(command.Id);
                await _userRepository.CommitAsync();

                return true;
            }, cancellationToken);

        return await result;
    }
}

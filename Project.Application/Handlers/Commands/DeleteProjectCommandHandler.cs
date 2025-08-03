using Common.Mediator.Interfaces;
using Project.Application.Models.Commands;
using Project.Domain.Models;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Application.Handlers.Commands;

public class DeleteProjectCommandHandler : ICommandHandler<DeleteProjectCommand, bool>
{
    private readonly IRepository<ProjectMongoEntity, ProjectDto> _projectRepository;

    public DeleteProjectCommandHandler(IRepository<ProjectMongoEntity, ProjectDto> projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<bool> HandleAsync(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        await _projectRepository.DeleteByIdAsync(request.Id);

        return true;
    }
}

using Common.Mediator.Interfaces;
using Project.Application.Models.Queries;
using Project.Domain.Models;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Application.Handlers.Queries;

public class GetByIdProjectQueryHandler : IQueryHandler<GetByIdProjectQuery, ProjectDto?>
{
    private readonly IRepository<ProjectMongoEntity, ProjectDto> _projectRepository;

    public GetByIdProjectQueryHandler(IRepository<ProjectMongoEntity, ProjectDto> projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDto?> HandleAsync(GetByIdProjectQuery request, CancellationToken cancellationToken)
    {
        return await _projectRepository.GetByIdAsync(request.Id);
    }
}

using Common.Exceprions;
using Common.Mediator.Interfaces;
using Project.Application.Models.Commands;
using Project.Domain.Models;
using Project.Domain.Validators;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Application.Handlers.Commands;

public class UpdateProjectCommandHandler : ICommandHandler<UpdateProjectCommand, ProjectDto>
{
    private readonly IRepository<ProjectMongoEntity, ProjectDto> _projectRepository;
    private readonly IUserApiClient _userApiClient;

    public UpdateProjectCommandHandler(
        IRepository<ProjectMongoEntity, ProjectDto> projectRepository,
        IUserApiClient userApiClient)
    {
        _projectRepository = projectRepository;
        _userApiClient = userApiClient;
    }

    public async Task<ProjectDto> HandleAsync(UpdateProjectCommand command, CancellationToken cancellationToken = default)
    {
        var isUserExist = await _userApiClient.IsUserExistAsync(command.UserId);

        if (!isUserExist)
        {
            throw new BadRequestException("User does not exist.");
        }

        var project = new ProjectDto
        {
            Id = command.Id,
            UserId = command.UserId,
            Name = command.Name,
            Charts = command.Charts?.Select(c => new ChartDto
            {
                Symbol = c.Symbol,
                Timeframe = c.Timeframe,
                Indicators = c.Indicators?.Select(i => new IndicatorDto
                {
                    Name = i.Name,
                    Parameters = i.Parameters
                }).ToList()
            }).ToList()
        };

        if (!ProjectValidator.IsValid(project))
        {
            throw new ApplicationValidationException("Project does not valid.");
        }

        await _projectRepository.UpdateAsync(project);

        return project;
    }
}

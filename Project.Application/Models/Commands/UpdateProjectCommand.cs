using Common.Mediator.Interfaces;
using Project.Domain.Models;

namespace Project.Application.Models.Commands;

public record UpdateProjectCommand(string Id, int UserId, string Name, IEnumerable<CreateChartsCommand>? Charts) : ICommand<ProjectDto>;

public record UpdateChartsCommand(string Symbol, string Timeframe, IEnumerable<CreateIndicatorCommand>? Indicators);

public record UpdateIndicatorCommand(string Name, string Parameters);

using Common.Mediator.Interfaces;
using Project.Domain.Models;

namespace Project.Application.Models.Commands;

public record CreateProjectCommand(int UserId, string Name, IEnumerable<CreateChartsCommand>? Charts) : ICommand<ProjectDto>;

public record CreateChartsCommand(string Symbol, string Timeframe, IEnumerable<CreateIndicatorCommand>? Indicators);

public record CreateIndicatorCommand(string Name, string Parameters);

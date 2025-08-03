using Common.Mediator.Interfaces;

namespace Project.Application.Models.Commands;

public record DeleteProjectCommand(string Id) : ICommand<bool>;

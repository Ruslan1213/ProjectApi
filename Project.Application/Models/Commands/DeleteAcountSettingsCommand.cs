using Common.Mediator.Interfaces;

namespace Project.Application.Models.Commands;

public record DeleteAcountSettingsCommand(string Id) : ICommand<bool>;

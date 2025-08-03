using Common.Mediator.Interfaces;
using Project.Domain.Models;

namespace Project.Application.Models.Commands;

public record UpdateAcountSettingsCommand(string Id, int UserId, string Language, string Theme) : ICommand<AccountSettingDto>;

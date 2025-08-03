using Common.Mediator.Interfaces;
using Project.Domain.Models;

namespace Project.Application.Models.Commands;

public record CreateAcountSettingsCommand(int UserId, string Language, string Theme) : ICommand<AccountSettingDto>;
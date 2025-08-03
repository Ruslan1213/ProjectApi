using Common.Mediator.Interfaces;
using Project.Domain.Models;

namespace Project.Application.Models.Queries;

public record GetByIdAccountSettingsQuery(string Id) : IQuery<AccountSettingDto?>;
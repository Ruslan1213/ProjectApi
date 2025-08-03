using Common.Mediator.Interfaces;
using Project.Application.Models.Commands;
using Project.Domain.Models;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Application.Handlers.Commands;

public class DeleteAcountSettingsCommandHandler : ICommandHandler<DeleteAcountSettingsCommand, bool>
{
    private readonly IRepository<AccountSetting, AccountSettingDto> _accountSettingsRepository;

    public DeleteAcountSettingsCommandHandler(IRepository<AccountSetting, AccountSettingDto> accountSettingsRepository)
    {
        _accountSettingsRepository = accountSettingsRepository;
    }

    public async Task<bool> HandleAsync(DeleteAcountSettingsCommand command, CancellationToken cancellationToken = default)
    {
        await _accountSettingsRepository.DeleteByIdAsync(command.Id);

        return true;
    }
}

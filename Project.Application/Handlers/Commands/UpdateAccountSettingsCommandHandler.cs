using Common.Exceprions;
using Common.Mediator.Interfaces;
using Project.Application.Models.Commands;
using Project.Domain.Models;
using Project.Domain.Validators;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Application.Handlers.Commands;

public class UpdateAccountSettingsCommandHandler : ICommandHandler<UpdateAcountSettingsCommand, AccountSettingDto>
{
    private readonly IRepository<AccountSetting, AccountSettingDto> _accountSettingsRepository;
    private readonly IUserApiClient _userApiClient;

    public UpdateAccountSettingsCommandHandler(IRepository<AccountSetting, AccountSettingDto> accountSettingsRepository,
        IUserApiClient userApiClient)
    {
        _accountSettingsRepository = accountSettingsRepository;
        _userApiClient = userApiClient;
    }
    public async Task<AccountSettingDto> HandleAsync(UpdateAcountSettingsCommand command, CancellationToken cancellationToken = default)
    {
        var isUserExist = await _userApiClient.IsUserExistAsync(command.UserId);

        if (!isUserExist)
        {
            throw new BadRequestException("User does not exist.");
        }

        var accountSettings = new AccountSettingDto
        {
            Id = command.Id,
            UserId = command.UserId,
            Language = command.Language,
            Theme = command.Theme
        };

        if (!AccountSettingValidator.IsValid(accountSettings))
        {
            throw new ApplicationValidationException("Acoount settings does not valid.");
        }

        await _accountSettingsRepository.UpdateAsync(accountSettings);

        return accountSettings;
    }
}

using Common.Mediator.Interfaces;
using Project.Application.Models.Queries;
using Project.Domain.Models;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Application.Handlers.Queries;

public class GetByIdAccountQueryHandler : IQueryHandler<GetByIdAccountSettingsQuery, AccountSettingDto?>
{
    private readonly IRepository<AccountSetting, AccountSettingDto> _accountSettingsRepository;
    public GetByIdAccountQueryHandler(IRepository<AccountSetting, AccountSettingDto> accountSettingsRepository)
    {
        _accountSettingsRepository = accountSettingsRepository;
    }
    public async Task<AccountSettingDto?> HandleAsync(GetByIdAccountSettingsQuery request, CancellationToken cancellationToken)
    {
        var accountSetting = await _accountSettingsRepository.GetByIdAsync(request.Id);
        return accountSetting;
    }
}

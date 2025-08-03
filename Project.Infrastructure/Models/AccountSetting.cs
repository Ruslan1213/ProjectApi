using Project.Domain.Models;

namespace Project.Infrastructure.Models;

[BsonCollection("settings")]
public class AccountSetting : BaseEntity<AccountSettingDto>
{
    public int UserId { get; set; }

    public string Language { get; set; } = null!;

    public string Theme { get; set; } = null!;

    public override void FromDomain(AccountSettingDto domain)
    {
        Id = domain.Id;
        UserId = domain.UserId;
        Language = domain.Language;
        Theme = domain.Theme;
    }

    public override AccountSettingDto MapToDomain()
    {
        return new AccountSettingDto
        {
            Id = Id,
            UserId = UserId,
            Language = Language,
            Theme = Theme
        };
    }
}

using Project.Domain.Constants;
using Project.Domain.Models;

namespace Project.Domain.Validators;

public class AccountSettingValidator
{
    public static bool IsValid(AccountSettingDto accountSetting)
    {
        if (string.IsNullOrWhiteSpace(accountSetting.Language) ||
            accountSetting.Language.Length > LengthConstants.LanguageLength)
        {
            return false;
        }
        if (string.IsNullOrWhiteSpace(accountSetting.Theme) ||
            accountSetting.Theme.Length > LengthConstants.ThemeLength)
        {
            return false;
        }
        if (string.IsNullOrWhiteSpace(accountSetting.Id))
        {
            return false;
        }

        return true;
    }
}

using UserSubscribtions.Domain.Constants;
using UserSubscribtions.Domain.Models;

namespace UserSubscribtions.Domain.Validators
{
    public static class UserValidator
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) &&
                email.Length >= ModelConstants.UserEmailMaxLength)
            {
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                name.Length >= ModelConstants.UserNameMinLength &&
                name.Length <= ModelConstants.UserNameMaxLength;
        }

        public static bool IsUserValid(User user)
        {
            return IsValidName(user.Name) &&
                   IsValidEmail(user.Email);
        }
    }
}

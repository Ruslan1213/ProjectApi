namespace UserSubscribtions.Domain.Constants
{
    public class ModelConstants
    {
        public const int UserNameMinLength = 2;

        public const int UserNameMaxLength = 100;

        public const int UserEmailMaxLength = 256;

        public const int SubscriptionTypeMaxLength = 50;

        public const int SubscriptionTypeMinLength = 3;

        public static readonly DateTime MinSubscriptionDate = new DateTime(2000, 1, 1);

        public static readonly DateTime MaxSubscriptionDate = new DateTime(2100, 12, 31);
    }
}

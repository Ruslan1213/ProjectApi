using UserSubscribtions.Domain.Constants;

namespace UserSubscribtions.Domain.Validators;

public static class SubscriptionValidator
{
    public static bool IsValidType(string type)
    {
        return !string.IsNullOrWhiteSpace(type) &&
               type.Length >= ModelConstants.SubscriptionTypeMinLength &&
               type.Length <= ModelConstants.SubscriptionTypeMaxLength;
    }
    public static bool IsValidSubscriptionDates(DateTime startDate, DateTime endDate)
    {
        return startDate >= ModelConstants.MinSubscriptionDate &&
               endDate <= ModelConstants.MaxSubscriptionDate &&
               startDate < endDate;
    }
    public static bool IsSubscriptionValid(Models.Subscription subscription)
    {
        return IsValidType(subscription.Type) &&
               IsValidSubscriptionDates(subscription.StartDate, subscription.EndDate);
    }
}

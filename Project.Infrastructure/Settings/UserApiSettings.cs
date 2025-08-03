namespace Project.Infrastructure.Settings;

internal class UserApiSettings
{
    public static string UserApiSettingsName = "UserApiSettings";

    public string BaseUrl { get; set; } = string.Empty;

    public static class UserApiPath
    {
        public static string UserExistPath = "/users/existence/{0}";
        public static string SuperSubscriptionsPath = "/users/super-subscriptions";
    }
}

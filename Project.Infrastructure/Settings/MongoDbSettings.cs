namespace Project.Infrastructure.Settings;

internal class MongoDbSettings
{
    public static string SettingsName = "MongoDbSettings";
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
}

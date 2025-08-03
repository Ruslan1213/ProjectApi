using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Project.Infrastructure.Clients;
using Project.Infrastructure.Data.Repositories;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Settings;

namespace Project.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(
            configuration.GetSection(MongoDbSettings.SettingsName));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = configuration
                .GetSection(MongoDbSettings.SettingsName)
                .Get<MongoDbSettings>();

            return new MongoClient(settings?.ConnectionString);
        });

        services.AddScoped(sp =>
        {
            var settings = configuration
                .GetSection(MongoDbSettings.SettingsName).Get<MongoDbSettings>();

            var client = sp.GetRequiredService<IMongoClient>();

            return client.GetDatabase(settings?.DatabaseName);
        });

        services.Configure<UserApiSettings>(
            configuration.GetSection(UserApiSettings.UserApiSettingsName));

        services.AddHttpClient<IUserApiClient, UserApiClient>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<UserApiSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IAccountSettingsRepository, AccountSettingsRepository>();

        return services;
    }
}

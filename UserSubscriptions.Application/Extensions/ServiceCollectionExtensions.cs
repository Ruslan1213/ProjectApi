using Common.Mediator.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using UserSubscriptions.Application.Handlers.Commands;
using UserSubscriptions.Application.Handlers.Queries;
using UserSubscriptions.Application.Models.Commands;
using UserSubscriptions.Application.Models.Queries;

namespace UserSubscriptions.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IQueryHandler<GetUserByIdQuery, UserDto?>, GetUserByIdQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetUserIdsByTypeQuery, int[]>, GetUserIdsByTypeQueryHandlers>();
        serviceCollection.AddScoped<IQueryHandler<GetUserExistenceByIdQuery, bool>, GetUserExistenceByIdQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetSubscriptionByIdQuery, SubscriptionDto?>, GetSubscriptionByIdQueryHandler>();

        serviceCollection.AddScoped<ICommandHandler<CreateUserCommand, CreateUserDto>, CreateUserCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<UpdateUserCommand, UserDto>, UpdateUserCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<DeleteUserCommand, bool>, DeleteUserCommandHandler>();

        serviceCollection.AddScoped<ICommandHandler<CreateSubscriptionCommand, CreateSubscriptionDto>, CreateSubscriptionCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<UpdateSubscriptionCommand, SubscriptionDto>, UpdateSubscriptionCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<DeleteSubscriptionCommand, bool>, DeleteSubscriptionCommandHandler>();

        return serviceCollection;
    }
}

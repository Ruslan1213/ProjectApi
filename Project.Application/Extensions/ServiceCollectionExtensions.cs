using Common.Mediator.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Project.Application.Handlers.Commands;
using Project.Application.Handlers.Queries;
using Project.Application.Models.Commands;
using Project.Application.Models.Queries;
using Project.Domain.Models;

namespace Project.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IQueryHandler<GetByIdAccountSettingsQuery, AccountSettingDto?>, GetByIdAccountQueryHandler>();
        services.AddScoped<IQueryHandler<GetByIdProjectQuery, ProjectDto?>, GetByIdProjectQueryHandler>();
        services.AddScoped<IQueryHandler<TopIndicatorQuery, IEnumerable<TopIndicatorQueryResult>>, TopIndicatorDtoQueryHandler>();

        services.AddScoped<ICommandHandler<CreateAcountSettingsCommand, AccountSettingDto>, CreateAccountSettingsCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateAcountSettingsCommand, AccountSettingDto>, UpdateAccountSettingsCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteAcountSettingsCommand, bool>, DeleteAcountSettingsCommandHandler>();

        services.AddScoped<ICommandHandler<CreateProjectCommand, ProjectDto>, CreateProjectCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProjectCommand, ProjectDto>, UpdateProjectCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteProjectCommand, bool>, DeleteProjectCommandHandler>();

        return services;
    }
}

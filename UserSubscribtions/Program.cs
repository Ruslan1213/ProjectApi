using Common.Mediator.Interfaces;
using Common.Mediator.Realisations;
using UserSubscribtions.Middlewares;
using UserSubscriptions.Application.Extensions;
using UserSubscriptions.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen();
builder.Services.AddScoped<IMediator, Mediator>()
    .AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

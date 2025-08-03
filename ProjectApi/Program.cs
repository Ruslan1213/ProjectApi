using Common.Mediator.Interfaces;
using Common.Mediator.Realisations;
using Project.Application.Extensions;
using Project.Infrastructure.Extensions;
using ProjectApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IMediator, Mediator>();

builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration);
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
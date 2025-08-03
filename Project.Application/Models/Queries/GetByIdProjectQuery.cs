using Common.Mediator.Interfaces;
using Project.Domain.Models;

namespace Project.Application.Models.Queries;

public record GetByIdProjectQuery(string Id) : IQuery<ProjectDto?>;

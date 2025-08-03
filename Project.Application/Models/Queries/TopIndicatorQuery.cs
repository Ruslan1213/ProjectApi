using Common.Mediator.Interfaces;

namespace Project.Application.Models.Queries;

public record TopIndicatorQuery() : IQuery<IEnumerable<TopIndicatorQueryResult>>;

public record TopIndicatorQueryResult(string Name, int Count);

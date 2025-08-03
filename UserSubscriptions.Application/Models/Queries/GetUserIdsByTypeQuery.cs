using Common.Mediator.Interfaces;

namespace UserSubscriptions.Application.Models.Queries;

public record class GetUserIdsByTypeQuery(string Type, int[] UserIds) : IQuery<int[]>;

using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Project.Domain.Models;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;
using Project.Infrastructure.Models.Statistics;

namespace Project.Infrastructure.Data.Repositories;

public class ProjectRepository : Repository<ProjectMongoEntity, ProjectDto>, IProjectRepository
{
    public ProjectRepository(IMongoDatabase database) : base(database) { }

    public async Task<IEnumerable<int>> GetIdsAsync()
    {
        return await _projectCollection
            .AsQueryable()
            .Select(x => x.UserId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TopResult>> GetTopIndicatorsAsync(params int[] superUserIds)
    {
        var pipeline = new BsonDocument[]
        {
            new BsonDocument("$match", new BsonDocument("UserId", new BsonDocument("$in", new BsonArray(superUserIds)))),
            new BsonDocument("$unwind", "$Charts"),
            new BsonDocument("$unwind", "$Charts.Indicators"),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$Charts.Indicators.Name" },
                { "count", new BsonDocument("$sum", 1) }
            }),
            new BsonDocument("$sort", new BsonDocument("count", -1)),
            new BsonDocument("$limit", 3)
        };

        var result = await _projectCollection
            .Aggregate<BsonDocument>(pipeline)
            .ToListAsync();

        var topIndicators = result
            .Select(b => new TopResult
            {
                Name = b["_id"].AsString,
                Count = b["count"].AsInt32
            })
            .ToList();

        return topIndicators;
    }

}

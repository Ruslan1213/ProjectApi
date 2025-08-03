using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Project.Domain.Models;
using Project.Infrastructure.Extensions;
using Project.Infrastructure.Interfaces;
using Project.Infrastructure.Models;

namespace Project.Infrastructure.Data.Repositories;

public class Repository<T, TDomain> : IRepository<T, TDomain>
    where T : BaseEntity<TDomain>, new()
    where TDomain : DomainDto
{
    private readonly IMongoDatabase _database;
    protected readonly IMongoCollection<T> _projectCollection;

    public Repository(IMongoDatabase database)
    {
        var collectionName = typeof(T).GetCollectionName();
        _projectCollection = database.GetCollection<T>(collectionName);
        _database = database;
    }

    public async Task<TDomain?> GetByIdAsync(string id)
    {
        var result = await _projectCollection
            .AsQueryable()
            .FirstOrDefaultAsync(x => x.Id == id);

        return result?.MapToDomain();
    }

    public async Task<IEnumerable<TDomain>> GetAllAsync()
    {
        var results = await _projectCollection
            .AsQueryable()
            .ToListAsync();

        return results
            .Select(x => x.MapToDomain());
    }

    public async Task<TDomain> AddAsync(TDomain domain)
    {
        var entity = new T();
        entity.FromDomain(domain);
        entity.Id = ObjectId.GenerateNewId().ToString();
        await _projectCollection.InsertOneAsync(entity);

        return entity.MapToDomain();
    }

    public async Task UpdateAsync(TDomain domain)
    {
        var entity = new T();
        entity.FromDomain(domain);

        await _projectCollection
             .ReplaceOneAsync(x => x.Id == entity.Id, entity);
    }

    public async Task DeleteByIdAsync(string id)
    {
        await _projectCollection.DeleteOneAsync(x => x.Id == id);
    }
}

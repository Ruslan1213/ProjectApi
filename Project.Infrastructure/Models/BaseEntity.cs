using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Project.Domain.Models;

namespace Project.Infrastructure.Models;

public abstract class BaseEntity<TDomain> where TDomain : DomainDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    public abstract TDomain MapToDomain();

    public abstract void FromDomain(TDomain domain);
}
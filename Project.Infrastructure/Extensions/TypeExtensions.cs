namespace Project.Infrastructure.Extensions;

internal static class TypeExtensions
{
    internal static string GetCollectionName(this Type documentType)
    {
        var attribute = documentType.GetCustomAttributes(typeof(BsonCollectionAttribute), true)
                                    .FirstOrDefault() as BsonCollectionAttribute
                                    ??
            throw new InvalidOperationException($"Missing BsonCollectionAttribute on {documentType.Name}");


        return attribute.CollectionName;
    }
}

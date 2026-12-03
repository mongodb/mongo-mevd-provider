# MongoDB.VectorData

The MongoDB provider for [Microsoft.Extensions.VectorData](https://learn.microsoft.com/dotnet/ai/vector-stores/overview).
It stores records as documents in MongoDB, and uses [Atlas Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
for vector search and [Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/) for hybrid (vector plus keyword) search.

Search needs a deployment that supports Atlas Search: an [Atlas cluster](https://www.mongodb.com/docs/atlas/getting-started/),
or [Atlas Local](https://www.mongodb.com/docs/atlas/cli/current/atlas-cli-deploy-local/) for development.

## Install

```bash
dotnet add package MongoDB.VectorData
```

## Example

```csharp
using Microsoft.Extensions.VectorData;
using MongoDB.Driver;
using MongoDB.VectorData;

var database = new MongoClient("<connection-string>").GetDatabase("<database-name>");
var vectorStore = new MongoVectorStore(database);

var hotels = vectorStore.GetCollection<string, Hotel>("hotels");

// Creates the collection, and its vector and full-text search indexes, if they don't exist.
await hotels.EnsureCollectionExistsAsync();

await hotels.UpsertAsync(new Hotel
{
    Id = "1",
    Name = "Seaside Inn",
    Description = "A quiet hotel by the beach.",
    City = "Lisbon",
    DescriptionEmbedding = await GetEmbeddingAsync("A quiet hotel by the beach."),
});

var query = await GetEmbeddingAsync("somewhere calm near the sea");

// Vector search, with a pre-filter on an indexed property.
await foreach (var result in hotels.SearchAsync(query, top: 3, new() { Filter = h => h.City == "Lisbon" }))
{
    Console.WriteLine($"{result.Record.Name}: {result.Score}");
}

// Hybrid search: vector search combined with keyword search over full-text indexed properties.
await foreach (var result in hotels.HybridSearchAsync(query, ["beach"], top: 3))
{
    Console.WriteLine($"{result.Record.Name}: {result.Score}");
}

// Replace with a call to your embedding model.
static Task<ReadOnlyMemory<float>> GetEmbeddingAsync(string text) => Task.FromResult(new ReadOnlyMemory<float>(new float[1536]));

public sealed class Hotel
{
    [VectorStoreKey]
    public required string Id { get; set; }

    [VectorStoreData]
    public required string Name { get; set; }

    [VectorStoreData(IsFullTextIndexed = true)]
    public required string Description { get; set; }

    [VectorStoreData(IsIndexed = true)]
    public required string City { get; set; }

    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public ReadOnlyMemory<float> DescriptionEmbedding { get; set; }
}
```

To have the provider generate embeddings, set an `IEmbeddingGenerator` from
[Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai) on `MongoVectorStoreOptions`
or `MongoCollectionOptions`, and declare the vector property as the source type (for example `string`).

## Dependency injection

`AddMongoVectorStore` and `AddMongoCollection<TRecord>` (in `Microsoft.Extensions.DependencyInjection`) register the
store or a `string`-keyed collection, using either an `IMongoDatabase` from the container or a connection string:

```csharp
builder.Services.AddMongoVectorStore("<connection-string>", "<database-name>");
builder.Services.AddMongoCollection<Hotel>("hotels", "<connection-string>", "<database-name>");
```

## Notes

- Keys can be `string`, `Guid`, `ObjectId`, `int`, or `long`, and are stored in `_id`. `Guid` and `ObjectId` keys are
  generated on upsert if empty.
- Properties used in search filters must be marked `IsIndexed = true`. Filters support equality, comparison, `&&`, `||`,
  negation, and `Contains` on an inline collection.
- Atlas builds search indexes asynchronously. Records upserted just before a search may not be returned yet.
- `MongoDynamicCollection` (or `MongoVectorStore.GetDynamicCollection`) works with `Dictionary<string, object?>`
  records and is compatible with trimming and NativeAOT.

For more, see the [Microsoft.Extensions.VectorData documentation](https://learn.microsoft.com/dotnet/ai/vector-stores/overview).

// Copyright (c) Microsoft. All rights reserved.

using Microsoft.Extensions.VectorData;
using MongoDB.Driver;

namespace MongoDB.VectorData;

/// <summary>
/// Options for creating a <see cref="MongoCollection{TKey, TRecord}"/> or <see cref="MongoDynamicCollection"/>.
/// </summary>
public sealed class MongoCollectionOptions : VectorStoreCollectionOptions
{
    internal static readonly MongoCollectionOptions Default = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="MongoCollectionOptions"/> class.
    /// </summary>
    public MongoCollectionOptions()
    {
    }

    internal MongoCollectionOptions(MongoCollectionOptions? source) : base(source)
    {
        this.VectorIndexName = source?.VectorIndexName ?? Default.VectorIndexName;
        this.FullTextSearchIndexName = source?.FullTextSearchIndexName ?? Default.FullTextSearchIndexName;
        this.MaxRetries = source?.MaxRetries ?? Default.MaxRetries;
        this.DelayInMilliseconds = source?.DelayInMilliseconds ?? Default.DelayInMilliseconds;
        this.NumCandidates = source?.NumCandidates ?? Default.NumCandidates;
    }

    /// <summary>
    /// Gets or sets the name of the Atlas Vector Search index. Defaults to <c>vector_index</c>.
    /// </summary>
    /// <remarks>
    /// <see cref="VectorStoreCollection{TKey, TRecord}.EnsureCollectionExistsAsync"/> creates the index if no index with
    /// this name exists. An existing index with this name is used as is, even if its definition differs from the model.
    /// </remarks>
    public string VectorIndexName { get; set; } = MongoConstants.DefaultVectorIndexName;

    /// <summary>
    /// Gets or sets the name of the Atlas Search index used for the keyword part of hybrid search.
    /// Defaults to <c>full_text_search_index</c>.
    /// </summary>
    /// <remarks>
    /// <see cref="VectorStoreCollection{TKey, TRecord}.EnsureCollectionExistsAsync"/> creates the index if no index with
    /// this name exists and the model has full-text searchable properties. An existing index with this name is used as is.
    /// </remarks>
    public string FullTextSearchIndexName { get; set; } = MongoConstants.DefaultFullTextSearchIndexName;

    /// <summary>
    /// Gets or sets the maximum number of times search-index creation, vector search, and hybrid search are retried
    /// after a <see cref="MongoException"/>. Defaults to 5.
    /// </summary>
    /// <remarks>
    /// Atlas Search indexes are built asynchronously, so these operations can fail briefly after a collection is created.
    /// </remarks>
    public int MaxRetries { get; set; } = 5;

    /// <summary>
    /// Gets or sets the delay, in milliseconds, between the retries controlled by <see cref="MaxRetries"/>. Defaults to 1000.
    /// </summary>
    public int DelayInMilliseconds { get; set; } = 1_000;

    /// <summary>
    /// Gets or sets the number of nearest-neighbor candidates (<c>numCandidates</c>) Atlas Vector Search considers.
    /// Defaults to <see langword="null"/>, which uses 10 times the number of results requested (skip + top).
    /// </summary>
    /// <remarks>
    /// Atlas requires a value no greater than 10,000 and no less than the number of results requested. Higher values
    /// improve accuracy at the cost of latency.
    /// </remarks>
    public int? NumCandidates { get; set; }
}

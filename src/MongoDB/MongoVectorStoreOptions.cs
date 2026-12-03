// Copyright (c) Microsoft. All rights reserved.

using Microsoft.Extensions.AI;

namespace MongoDB.VectorData;

/// <summary>
/// Options for creating a <see cref="MongoVectorStore"/>.
/// </summary>
public sealed class MongoVectorStoreOptions
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MongoVectorStoreOptions"/> class.
    /// </summary>
    public MongoVectorStoreOptions()
    {
    }

    internal MongoVectorStoreOptions(MongoVectorStoreOptions? source)
    {
        this.EmbeddingGenerator = source?.EmbeddingGenerator;
    }

    /// <summary>
    /// Gets or sets the default embedding generator for the collections this vector store creates. A generator set on a
    /// vector property in the collection definition takes precedence.
    /// </summary>
    public IEmbeddingGenerator? EmbeddingGenerator { get; set; }
}

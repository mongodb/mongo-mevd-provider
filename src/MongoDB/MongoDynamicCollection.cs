// Copyright (c) Microsoft. All rights reserved.

using System;
using System.Collections.Generic;
using Microsoft.Extensions.VectorData;
using MongoDB.Driver;

namespace MongoDB.VectorData;

/// <summary>
/// A MongoDB vector store collection whose records are <c>Dictionary&lt;string, object?&gt;</c> instances, with the schema
/// given by <see cref="VectorStoreCollectionOptions.Definition"/>.
/// </summary>
/// <remarks>
/// Unlike <see cref="MongoCollection{TKey, TRecord}"/>, this type does not use reflection-based serialization, so it is
/// compatible with trimming and NativeAOT.
/// </remarks>
#pragma warning disable CA1711 // Identifiers should not have incorrect suffix
public sealed class MongoDynamicCollection : MongoCollection<object, Dictionary<string, object?>>
#pragma warning restore CA1711 // Identifiers should not have incorrect suffix
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MongoDynamicCollection"/> class.
    /// </summary>
    /// <param name="mongoDatabase">The database that contains the collection.</param>
    /// <param name="name">The name of the MongoDB collection.</param>
    /// <param name="options">Options for the collection. <see cref="VectorStoreCollectionOptions.Definition"/> is required.</param>
    /// <exception cref="ArgumentException"><paramref name="options"/> has no <see cref="VectorStoreCollectionOptions.Definition"/>.</exception>
    public MongoDynamicCollection(IMongoDatabase mongoDatabase, string name, MongoCollectionOptions options)
        : base(
            mongoDatabase,
            name,
            static options => new MongoModelBuilder()
                .BuildDynamic(
                    options.Definition ?? throw new ArgumentException("Definition is required for dynamic collections"),
                    options.EmbeddingGenerator),
            options)
    {
    }
}

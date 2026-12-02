# Breaking changes

This document lists the breaking changes between the previously published Microsoft
package, [`Microsoft.SemanticKernel.Connectors.MongoDB`](https://www.nuget.org/packages/Microsoft.SemanticKernel.Connectors.MongoDB)
(published by Microsoft from the [semantic-kernel](https://github.com/microsoft/semantic-kernel)
repository), and `MongoDB.VectorData` (this repository). It was compared against
`Microsoft.SemanticKernel.Connectors.MongoDB` `1.74.0-preview`.

This is a preview package, so API and behavior may still change. Record every further break
here (see "Versioning conventions" in [`AGENTS.md`](../AGENTS.md)).

## Package identity

| | `Microsoft.SemanticKernel.Connectors.MongoDB` | `MongoDB.VectorData` |
|---|---|---|
| NuGet package ID | `Microsoft.SemanticKernel.Connectors.MongoDB` | `MongoDB.VectorData` |
| Assembly name | `Microsoft.SemanticKernel.Connectors.MongoDB` | `MongoDB.VectorData` |
| Namespace of the public types | `Microsoft.SemanticKernel.Connectors.MongoDB` | `MongoDB.VectorData` |
| Strong-name public key token | `f300afd708cefcd3` (Microsoft) | `94992a530f44e321` (MongoDB, the same key as `MongoDB.Driver`) |

**What to do.** Replace the package reference, and replace
`using Microsoft.SemanticKernel.Connectors.MongoDB;` with `using MongoDB.VectorData;`. Code
that only uses the DI extensions needs no `using` change: `MongoServiceCollectionExtensions`
(`AddMongoVectorStore`, `AddMongoCollection<TRecord>`) is still in the
`Microsoft.Extensions.DependencyInjection` namespace.

The same public types are exposed under the new namespace: `MongoVectorStore`,
`MongoCollection<TKey, TRecord>`, `MongoDynamicCollection`, `MongoVectorStoreOptions`,
`MongoCollectionOptions` and `MongoServiceCollectionExtensions`. A comparison of the two
assemblies' metadata found the same public type and method names with the same parameter
counts; this was not a full signature or behavior comparison.

## Target frameworks

| `Microsoft.SemanticKernel.Connectors.MongoDB` 1.74.0-preview | `MongoDB.VectorData` |
|---|---|
| `net10.0`, `net8.0`, `netstandard2.1`, `net472` | `net11.0`, `net10.0`, `net8.0`, `net472` |

The package now targets the current STS release, the last two LTS releases, and .NET
Framework 4.7.2. These will roll over as new .NET versions ship.

**`netstandard2.1` is removed**, along with every other `netstandard` dependency. The
MongoDB C# Driver v4 dropped `netstandard` too, so a `netstandard2.1` build could not have
taken a dependency on it.

**Who is affected.** Projects that consumed the Microsoft package through its
`netstandard2.1` asset, i.e. anything that targets `netstandard2.0`/`netstandard2.1` or a
runtime that can only consume .NET Standard (for example Unity, Xamarin, or .NET Core 3.1
and .NET 5-7 applications). NuGet will report that the package has no compatible asset
(`NU1202`). Projects targeting `net8.0` or later, or .NET Framework 4.7.2 or later, are
unaffected. There is no workaround that keeps a `netstandard` consumer on this package;
retarget the consuming project to `net8.0` or later.

## Dependencies

The minimum versions of the package's dependencies have moved up:

| Dependency | `Microsoft.SemanticKernel.Connectors.MongoDB` 1.74.0-preview | `MongoDB.VectorData` 1.0.0-preview.1 |
|---|---|---|
| `Microsoft.Extensions.VectorData.Abstractions` | 10.1.0 | 11.0.0 |
| `Microsoft.Extensions.AI.Abstractions` | 10.4.0 | 11.0.0 |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | 10.0.4 | 11.0.0 |
| `MongoDB.Driver` | 3.5.2 | 3.12.0 |

Applications pinned to older versions of these packages will need to update them.

## Build requirements (contributors)

Building this repository requires the .NET 11 SDK (see `global.json`), and the test
projects run on `net11.0`.

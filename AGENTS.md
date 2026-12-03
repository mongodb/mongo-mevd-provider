# AGENTS.md — MongoDB.VectorData provider

## Overview
The MongoDB provider for [Microsoft.Extensions.VectorData](https://learn.microsoft.com/dotnet/ai/vector-stores/overview) (MEVD). Bridges MEVD's `VectorStore` / `VectorStoreCollection<TKey, TRecord>` abstractions onto MongoDB Atlas Vector Search and Atlas Search, using the official [MongoDB C# driver](https://github.com/mongodb/mongo-csharp-driver). Records are stored as BSON documents and queried via the Atlas `$vectorSearch` / `$search` aggregation stages.

## Tech Stack
- Single source project (`src/MongoDB/`) packaged as `MongoDB.VectorData` on NuGet.
- **Multi-target**: `net11.0`, `net10.0`, `net8.0`, `net472` (the current STS release, the last two LTS releases, and .NET Framework; no `netstandard` targets). Add the next STS/LTS and drop the oldest LTS as .NET releases roll over. AOT-compatible on `net8.0`+ (`IsAotCompatible=true`), guarded with `[RequiresDynamicCode]` / `[RequiresUnreferencedCode]` on the non-dynamic paths. `net472` relies on shims under `src/LegacySupport/` for `[RequiresDynamicCode]`, `[CallerArgumentExpression]`, `System.Index/Range`, `UnreachableException`, `IsExternalInit`. The shims are wired in `eng/LegacySupport.props`.
- **Strong-named**: every assembly, tests included, is signed with `MongoDB.Driver.snk` (the C# driver's key; token `94992a530f44e321`) via the root `Directory.Build.props`. On `net472` a strong-named assembly can only reference strong-named assemblies, so a new unsigned dependency fails the build with CS8002 (an error under `TreatWarningsAsErrors`). `InternalsVisibleTo` items need `Key="$(MongoPublicKey)"`.
- **MEVD and AI abstractions** are pinned in `Directory.Packages.props`: `Microsoft.Extensions.VectorData.Abstractions`, `Microsoft.Extensions.AI.Abstractions`, `Microsoft.Extensions.VectorData.ConformanceTests` (test-only). The C# driver is pinned via `MongoDB.Driver`. Transitive pins `SharpCompress` / `Snappier` override vulnerable versions the driver brings in.
- `<Nullable>enable</Nullable>` everywhere via `Directory.Build.props`. `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` — every analyzer warning fails the build.
- `<ImplicitUsings>enable</ImplicitUsings>` — don't add redundant `using System;` lines to new files in `src/`.
- xUnit + Moq for tests. Conformance tests inherit from MEVD's shared test suite (`Microsoft.Extensions.VectorData.ConformanceTests`).
- `[assembly: CollectionBehavior(DisableTestParallelization = true)]` in `test/MongoDB.ConformanceTests/Properties/AssemblyInfo.cs` — conformance tests run serially (shared Atlas Local container + shared search indexes).

## Project Structure
- `src/MongoDB/` — the provider. **Flat** (no subdirectories) — area boundaries are file-based, not folder-based; see per-file groupings in `src/MongoDB/AGENTS.md`.
- `src/LegacySupport/` — compiler-attribute / BCL shims so `net472` can compile annotations and types added in later runtimes.
- `test/MongoDB.UnitTests/` — fast unit tests that don't touch MongoDB (mapping, filter translation, DI registration).
- `test/MongoDB.ConformanceTests/` — MEVD's standard provider-conformance suite plus MongoDB-specific tests (BSON mapping, hybrid search, key types). Requires a real MongoDB Atlas-search-capable server (Atlas Local container by default).

## Editing
- All `src/` code obeys `<Nullable>enable</Nullable>` — annotate new types accordingly.
- `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`: a new analyzer warning fails the build. If you must suppress, scope the suppression as narrowly as possible (file-level `#pragma warning disable X` with a matching `restore`, or a `[SuppressMessage]` with justification).
- Conditional code across target frameworks uses the BCL-defined `NET` symbol (i.e. `#if NET` for `net8.0`/`net10.0`/`net11.0`, the implicit `else` covers `net472`). Patterns to watch for: `DateOnly` is gated `#if NET`; `[ModuleInitializer]` is shimmed on the legacy targets via `src/LegacySupport/`.
- AOT-compat: methods that use reflection-driven BSON serialization (`MongoCollection<TKey, TRecord>` non-dynamic ctor, `MongoVectorStore.GetCollection<TKey, TRecord>`, all `AddMongoCollection<TRecord>` and `AddMongoVectorStore` overloads, `MongoServiceCollectionExtensions` extension methods registering them) carry `[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`. The dynamic path (`MongoDynamicCollection` / `GetDynamicCollection`) is the trim-/AOT-safe alternative — do not add reflection without the attributes, and don't drop the attributes from existing methods.
- Preserve any file BOM you find. New files don't need one.

## Versioning conventions
This is a **preview** package (`<Version>1.0.0-preview.1</Version>` in `src/MongoDB/MongoDB.csproj`). API surface is allowed to change, but every break should still be conscious — particularly anything in MEVD-abstraction overrides (whose shapes are dictated by MEVD itself), DI-extension signatures, public option-class properties / defaults, and observable BSON shape (storage names, key element name `_id`, vector serialization). Record every break in `docs/breaking-changes.md` (which is written relative to the previously published `Microsoft.SemanticKernel.Connectors.MongoDB` package, until this package has its own releases). Treat as breaks:

- Adding or removing a target framework in `src/MongoDB/MongoDB.csproj`.
- Changing or removing the strong-name key (`MongoDB.Driver.snk`, wired in `Directory.Build.props`) — it is part of the assembly identity.
- Public API signature, default, or visibility changes on `MongoVectorStore`, `MongoCollection<TKey, TRecord>`, `MongoDynamicCollection`, `MongoVectorStoreOptions`, `MongoCollectionOptions`, `MongoServiceCollectionExtensions`.
- Behavior changes that alter persisted-document shape: storage-name policy, the `_id` ↔ data-model-key mapping in `MongoMapper`, Guid representation (standard via the convention in `MongoMapper`), vector serialization shape.
- Default-value changes in `MongoCollectionOptions` (`VectorIndexName`, `FullTextSearchIndexName`, `MaxRetries`, `DelayInMilliseconds`, `NumCandidates`).
- `MongoConstants` values that escape into stored data or indexes — `DefaultVectorIndexName`, `DefaultFullTextSearchIndexName`, `MongoReservedKeyPropertyName`, `DefaultDistanceFunction`, `DefaultIndexKind`.

`AssemblyVersion` deliberately follows the package version (1.1.0 → 1.1.0.0), as in `MongoDB.Driver`; don't pin it to the major version. Pinning (as EF6 did with 6.0.0.0) avoids binding redirects on .NET Framework, but makes it impossible to tell which build is loaded and is a worse experience overall. .NET Framework consumers use binding redirects, which they already need for the driver.

## Async conventions
The provider implements MEVD's async surface (every `VectorStoreCollection<TKey, TRecord>` override is async). Library code uses `ConfigureAwait(false)` consistently — both for `Task`/`Task<T>` await and for `IAsyncEnumerable` (`await foreach (... in source.ConfigureAwait(false))`). `CancellationToken` flows from MEVD callers through to driver calls unchanged; new async methods must take a `CancellationToken` (annotated `[EnumeratorCancellation]` on async iterators) and pass it on.

## Commands
- Build everything: `dotnet build MongoDB.VectorData.slnx -c Release`.
- Run unit tests (no MongoDB needed): `dotnet test test/MongoDB.UnitTests`.
- Run conformance tests against a local Atlas-search container (Docker required): `dotnet test test/MongoDB.ConformanceTests`. The fixture boots `mongodb/mongodb-atlas-local:latest` via Testcontainers if no `MongoDB:ConnectionURL` is configured.
- Run conformance tests against a specific cluster: either set `MongoDB__ConnectionURL=<conn-string>` in the environment, or create `test/MongoDB.ConformanceTests/testsettings.development.json` with `{ "MongoDB": { "ConnectionURL": "<conn-string>" } }` (gitignored). See `test/MongoDB.ConformanceTests/Support/MongoTestEnvironment.cs`.
- Run one conformance test class: `dotnet test test/MongoDB.ConformanceTests --filter "FullyQualifiedName~MongoFilterTests"`.

## Testing
- **Unit tests** mock `IMongoCollection<BsonDocument>` / `IMongoDatabase` via Moq and assert mapper output, filter-translator BSON output, and DI-registration shape. No MongoDB connection required.
- **Conformance tests** require an Atlas-search-capable cluster. `MongoTestEnvironment` (`test/MongoDB.ConformanceTests/Support/`) reads `MongoDB:ConnectionURL` from `testsettings.json` (none is committed), the gitignored `testsettings.development.json`, or environment variables. If none is set, `MongoTestStore.StartAsync()` boots a `mongodb/mongodb-atlas-local:latest` container via `MongoDbAtlasBuilder` and reuses it for the test-process lifetime.
- Atlas Search index builds are eventually consistent, so the fixture rebuilds search indexes before querying; see "The search-index rebuild dance" in `test/MongoDB.ConformanceTests/AGENTS.md`.
- The conformance project targets `net11.0`, plus `net472` on Windows only (`$(NetFrameworkTfm)` in `test/Directory.Build.props`); the unit-test project is `net11.0` only.
- CI: GitHub Actions (`.github/workflows/Build.yml`) builds, runs both test projects on `net11.0`, and packs. Evergreen (`evergreen/evergreen.yml`, see `evergreen/README.md`) runs Windows (all TFMs) and Ubuntu conformance builds, and the tag-triggered signing and NuGet release.
- The `Microsoft.Extensions.VectorData.ConformanceTests` package supplies most test classes; the project mostly provides MongoDB-specific fixture classes and a handful of MongoDB-only tests (`MongoBsonMappingTests`, `MongoIndexKindTests`, etc.).

## Commit and PR conventions
- The `AssemblyName` and `RootNamespace` are both `MongoDB.VectorData` — keep `using` directives consistent.
- Issues are tracked in Jira's CSHARP project (see `CONTRIBUTING.md`).
- No JIRA-prefix convention for commits (unlike the EF Core provider's `EF-NNNN:`). PRs are squash-merged with a concise descriptive subject; GitHub appends `(#N)`.

## Functional areas

The source tree is flat, so area boundaries are by file group rather than by directory. Each area has its own section in `src/MongoDB/AGENTS.md` and a corresponding read-only reviewer sub-agent in `.claude/agents/`.

| Area | Files | Reviewer |
|---|---|---|
| Collection lifecycle, CRUD, search execution, retry & error handling | `MongoCollection.cs`, `MongoDynamicCollection.cs`, `MongoVectorStore.cs`, `MongoCollectionCreateMapping.cs`, `MongoCollectionTestHook.cs`, `MongoConstants.cs`, `VectorStoreErrorHandler.cs`, `ErrorHandlingAsyncCursor.cs`, `Throw.cs`, `MongoClientMetadata.cs` | `collection-reviewer` |
| Record↔BSON mapping & model building | `MongoMapper.cs`, `MongoDynamicMapper.cs`, `MongoModelBuilder.cs`, `BsonValueFactory.cs`, `IMongoMapper.cs` | `mapping-reviewer` |
| LINQ-filter translation & search-pipeline construction | `MongoFilterTranslator.cs`, `MongoCollectionSearchMapping.cs` | `search-reviewer` |
| Public DI extensions & user-facing options | `MongoServiceCollectionExtensions.cs`, `MongoVectorStoreOptions.cs`, `MongoCollectionOptions.cs` | `public-api-reviewer` |
| Conformance-test suite & MongoDB-specific test infra | `test/MongoDB.ConformanceTests/**` | `conformance-reviewer` |

Build files (`src/MongoDB/MongoDB.csproj`, `Directory.Build.props`, `Directory.Packages.props`, `eng/`) have no area reviewer; the cross-cutting `mevd-conformance-reviewer` (TFMs, AOT/trim, signing) and `api-stability-reviewer` cover them.

## Cross-cutting reviewers

These reviewers have no per-area `AGENTS.md`; they apply a single lens across the whole diff and run on **every** invocation of `/review-mevd-provider`.

| Concern | Reviewer |
|---|---|
| Public API / breaking changes (signatures, defaults, visibility, behavior of unchanged signatures, persisted-document shape) | `api-stability-reviewer` |
| MEVD abstraction compliance (correct override shape on `VectorStore` / `VectorStoreCollection<TKey, TRecord>` / `IKeywordHybridSearchable<TRecord>`); multi-target hygiene (`net11`/`net10`/`net8`/`net472`, AOT/trim attributes); driver-version compatibility | `mevd-conformance-reviewer` |
| Security — credential redaction in connection strings, no hardcoded credentials, TLS surfaces, no exception messages that leak connection strings or KMS material | `security-reviewer` |

## PR-summary reviewer (external PR mode only)

When `/review-mevd-provider` is invoked with a PR number, one additional reviewer runs:

| Concern | Reviewer |
|---|---|
| Holistic "what does this PR do, and is it a good change?" — reads the PR body and the full diff | `pr-summary-reviewer` |

## External references

- [Microsoft.Extensions.VectorData docs](https://learn.microsoft.com/dotnet/ai/vector-stores/overview) — authoritative for the MEVD abstractions (`VectorStore`, `VectorStoreCollection<TKey, TRecord>`, `IVectorSearchable<TRecord>`, `IKeywordHybridSearchable<TRecord>`, `VectorStoreCollectionDefinition`, `VectorStoreProperty` subtypes).
- [Microsoft.Extensions.VectorData source](https://github.com/dotnet/extensions/tree/main/src/Libraries/Microsoft.Extensions.VectorData.Abstractions) — for `ProviderServices` internals (`CollectionModel`, `CollectionModelBuilder`, `FilterTranslatorBase`, `PropertyModel` subtypes) that the provider extends.
- [MongoDB.Driver](https://github.com/mongodb/mongo-csharp-driver) — every BSON serializer, `IMongoCollection<BsonDocument>` call, and pipeline stage the provider emits lives here.
- [Atlas Vector Search docs](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-stage/) — `$vectorSearch` semantics, `numCandidates`, similarity functions, pre-filter constraints.
- [Atlas Search docs](https://www.mongodb.com/docs/atlas/atlas-search/) — `$search`, full-text index definitions, `text` operator semantics.
- [Atlas Local](https://www.mongodb.com/docs/atlas/cli/current/atlas-cli-deploy-local/) — the `mongodb/mongodb-atlas-local` Docker image used by the conformance Testcontainers fixture.

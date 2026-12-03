# MongoDB.VectorData

The MongoDB provider for [Microsoft.Extensions.VectorData](https://learn.microsoft.com/dotnet/ai/vector-stores/overview),
published on NuGet as [`MongoDB.VectorData`](https://www.nuget.org/packages/MongoDB.VectorData). It supports vector search
through Atlas Vector Search and hybrid search through Atlas Search.

```bash
dotnet add package MongoDB.VectorData
```

See the [package README](src/MongoDB/README.md) for an example and usage notes. This package replaces
`Microsoft.SemanticKernel.Connectors.MongoDB`; [docs/breaking-changes.md](docs/breaking-changes.md) lists what changed.

## Building

Requires the .NET SDK pinned in [global.json](global.json). The package targets `net11.0`, `net10.0`, `net8.0`, and `net472`.

```bash
dotnet build MongoDB.VectorData.slnx -c Release
```

## Testing

Unit tests don't need a database:

```bash
dotnet test test/MongoDB.UnitTests
```

Conformance tests run the shared Microsoft.Extensions.VectorData provider test suite plus MongoDB-specific tests. By
default they start a `mongodb/mongodb-atlas-local` container with Testcontainers, so Docker must be running:

```bash
dotnet test test/MongoDB.ConformanceTests
```

To use an existing deployment that supports Atlas Search instead, set the `MongoDB__ConnectionURL` environment variable,
or create `test/MongoDB.ConformanceTests/testsettings.development.json` (gitignored):

```json
{
  "MongoDB": {
    "ConnectionURL": "<connection-string>"
  }
}
```

## CI and releases

GitHub Actions ([.github/workflows/Build.yml](.github/workflows/Build.yml)) builds and tests pull requests. Evergreen runs
the full test matrix, including `net472` on Windows, and publishes a release to NuGet when a version tag such as `v1.0.0` is pushed. See
[evergreen/README.md](evergreen/README.md).

## Repository layout

| Path | Contents |
|---|---|
| `src/MongoDB/` | The provider |
| `src/LegacySupport/` | Polyfills that let the `net472` build compile |
| `test/MongoDB.UnitTests/` | Unit tests |
| `test/MongoDB.ConformanceTests/` | Conformance and MongoDB-specific integration tests |
| `evergreen/` | Evergreen CI and release scripts |

Guidance for coding agents (and a useful overview for people) is in [AGENTS.md](AGENTS.md).

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

[MIT](LICENSE)

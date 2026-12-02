# Contributing to MongoDB.VectorData

This repo contains the MongoDB provider for [Microsoft.Extensions.VectorData](https://learn.microsoft.com/dotnet/ai/vector-stores/overview).

## Tracking issues

Issues are tracked in the [CSHARP project in Jira](https://jira.mongodb.org/projects/CSHARP/issues/). Before starting
work on a bug fix or feature, check for an existing issue and read its discussion, or create one, and wait for guidance
from the team, so you don't build something that won't be accepted. A typo fix doesn't need an issue.

## Building and testing

Install the .NET SDK version in [global.json](global.json), and have Docker running for the conformance tests, which
start an Atlas Local container. Then:

```bash
dotnet build MongoDB.VectorData.slnx
dotnet test test/MongoDB.UnitTests
dotnet test test/MongoDB.ConformanceTests
```

See the [README](README.md#testing) to run the conformance tests against your own deployment instead.

## Submitting a pull request

Fork the repo, push your changes to a branch on your fork, and open a pull request against `main` that explains what
you changed and why. Squash your work into one commit, and rebase on the latest `main` first.

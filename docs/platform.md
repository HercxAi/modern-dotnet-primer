# ASP.NET Core, EF Core, Aspire, and AI

## ASP.NET Core

- **.NET 8:** keyed DI, Native AOT minimal APIs, `CreateSlimBuilder`, Identity endpoints, `IExceptionHandler`.
- **.NET 9:** built-in OpenAPI (`AddOpenApi` / `MapOpenApi`), HybridCache, static asset fingerprinting.
- **.NET 10:** OpenAPI 3.1, Blazor WebAssembly preloading, Identity passkeys.
- **.NET 11:** OpenAPI 3.2, async Minimal API validation, C# unions in JSON request and response bodies.

The sample host is [src/Primer.Web/Program.cs](../src/Primer.Web/Program.cs). Integration tests cover `/`, keyed clocks, todos, HybridCache, OpenAPI, and union lookup.

Blazor UI samples are omitted from CI because they need a browser. The release notes above are the source of truth for those features.

## EF Core

SQLite samples cover complex types (EF 8), primitive collections (EF 8), `ExecuteUpdate`, JSON complex properties, and named query filters (EF 10). SQL Server vector search is documented by Microsoft and is not executed here because CI has no SQL Server.

Samples: [EfCoreSamples.cs](../src/Primer.Samples/Data/EfCoreSamples.cs)

## .NET Aspire

Aspire arrived with .NET 8 and is now on its own cadence. The primer records the app-host shape without starting the dashboard or pulling container images in CI.

Samples: [AspireAppHostSample.cs](../src/Primer.Samples/Aspire/AspireAppHostSample.cs)

## Microsoft.Extensions.AI

`IChatClient` is the provider-neutral chat abstraction introduced with the .NET 9 AI building blocks. Samples use an in-process echo client so tests need no API key.

Samples: [AiAndTensorSamples.cs](../src/Primer.Samples/Runtime/AiAndTensorSamples.cs)

## Performance

BenchmarkDotNet compares:

- `Dictionary` vs `FrozenDictionary` lookups
- `IndexOfAny(char[])` vs `SearchValues<char>`
- scalar add vs `TensorPrimitives.Add`

```bash
dotnet run --project src/Primer.Benchmarks -- -i -j Dry -f '*'
```

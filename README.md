# Modern .NET Primer

A hands-on primer to the .NET and C# features that shipped from late 2023 through the end of 2026.

| Release | Date | Support | Language |
| --- | --- | --- | --- |
| .NET 8 | November 2023 | LTS, ended 10 Nov 2026 | C# 12 |
| .NET 9 | November 2024 | STS, ended 10 Nov 2026 | C# 13 |
| .NET 10 | November 2025 | LTS, supported through 14 Nov 2028 | C# 14 |
| .NET 11 | 10 November 2026 | STS, supported through 14 Nov 2028 | C# 15 |

This repository targets **.NET 11 / C# 15**, the current release as of December 2026. Features from .NET 8–10 remain in the libraries and are demonstrated on the current runtime. The only isolated preview is C# 15 memory-safety, which still requires `LangVersion=preview`.

Author: [Jeffery Olfert](https://github.com/HercxAi)

## What you get

- One sample file per feature, with several small runnable examples and a before/after comparison where it helps
- A one-line explanation of why each feature matters
- xUnit tests that execute the samples
- BenchmarkDotNet comparisons for FrozenDictionary, SearchValues, and TensorPrimitives
- An ASP.NET Core minimal API that shows keyed DI, OpenAPI, HybridCache, and C# unions
- File-based apps (`dotnet run --file app.cs`)
- GitHub Actions that build and test on the .NET 11 SDK

## Quick start

```bash
dotnet --version   # 11.0.101 or a later .NET 11 SDK
dotnet test ModernDotnetPrimer.slnx
dotnet run --project src/Primer.Web
dotnet run --file file-based/hello.cs
dotnet run --project src/Primer.Benchmarks -- -i -j Dry -f '*'
```

OpenAPI document: `http://localhost:5080/openapi/v1.json`

## Learning path

1. **C# 12** — primary constructors, collection expressions, inline arrays. Start here if you are coming from C# 11.
2. **.NET 8 runtime** — `TimeProvider`, frozen collections, `SearchValues`, keyed DI.
3. **C# 13 / .NET 9** — `params` collections, `Lock`, `Task.WhenEach`, LINQ `CountBy` / `AggregateBy`, HybridCache, tensors.
4. **C# 14 / .NET 10** — `field`, extension members, file-based apps, stricter JSON, numeric string ordering.
5. **C# 15 / .NET 11** — unions, closed hierarchies, collection-expression arguments, LINQ outer joins, Zstandard, `Microsoft.Extensions.AI`.
6. **ASP.NET Core and EF Core** — run `Primer.Web` and the EF samples against SQLite.

Read the release notes next to the code:

- [C# 12](docs/csharp-12.md)
- [C# 13](docs/csharp-13.md)
- [C# 14](docs/csharp-14.md)
- [C# 15](docs/csharp-15.md)
- [.NET 8 runtime and libraries](docs/dotnet-8.md)
- [.NET 9 runtime and libraries](docs/dotnet-9.md)
- [.NET 10 runtime and libraries](docs/dotnet-10.md)
- [.NET 11 runtime and libraries](docs/dotnet-11.md)
- [ASP.NET Core, EF Core, Aspire, and AI](docs/platform.md)

## Feature matrix

| Feature | Version | Sample |
| --- | --- | --- |
| Primary constructors | C# 12 | [PrimaryConstructors.cs](src/Primer.Samples/CSharp12/PrimaryConstructors.cs) |
| Collection expressions | C# 12 | [CollectionExpressions.cs](src/Primer.Samples/CSharp12/CollectionExpressions.cs) |
| Inline arrays | C# 12 | [InlineArrays.cs](src/Primer.Samples/CSharp12/InlineArrays.cs) |
| Default lambda parameters | C# 12 | [DefaultLambdaParameters.cs](src/Primer.Samples/CSharp12/DefaultLambdaParameters.cs) |
| `ref readonly` parameters | C# 12 | [RefReadonlyParameters.cs](src/Primer.Samples/CSharp12/RefReadonlyParameters.cs) |
| Alias any type | C# 12 | [AliasAnyType.cs](src/Primer.Samples/CSharp12/AliasAnyType.cs) |
| `Experimental` attribute | C# 12 | [ExperimentalAttributeSamples.cs](src/Primer.Samples/CSharp12/ExperimentalAttributeSamples.cs) |
| `params` collections | C# 13 | [ParamsCollections.cs](src/Primer.Samples/CSharp13/ParamsCollections.cs) |
| `System.Threading.Lock` | C# 13 / .NET 9 | [LockType.cs](src/Primer.Samples/CSharp13/LockType.cs) |
| `\e` escape | C# 13 | [EscapeSequence.cs](src/Primer.Samples/CSharp13/EscapeSequence.cs) |
| Method-group natural type | C# 13 | [MethodGroupNaturalType.cs](src/Primer.Samples/CSharp13/MethodGroupNaturalType.cs) |
| `^` in object initializers | C# 13 | [IndexFromEndInitializers.cs](src/Primer.Samples/CSharp13/IndexFromEndInitializers.cs) |
| `ref` locals in async/iterators | C# 13 | [RefInAsyncAndIterators.cs](src/Primer.Samples/CSharp13/RefInAsyncAndIterators.cs) |
| `ref struct` interfaces | C# 13 | [RefStructInterfaces.cs](src/Primer.Samples/CSharp13/RefStructInterfaces.cs) |
| `allows ref struct` | C# 13 | [AllowsRefStruct.cs](src/Primer.Samples/CSharp13/AllowsRefStruct.cs) |
| Partial properties | C# 13 | [PartialProperties.cs](src/Primer.Samples/CSharp13/PartialProperties.cs) |
| Overload resolution priority | C# 13 | [OverloadResolutionPriority.cs](src/Primer.Samples/CSharp13/OverloadResolutionPriority.cs) |
| Extension members | C# 14 | [ExtensionMembers.cs](src/Primer.Samples/CSharp14/ExtensionMembers.cs) |
| `field` keyword | C# 14 | [FieldKeyword.cs](src/Primer.Samples/CSharp14/FieldKeyword.cs) |
| Null-conditional assignment | C# 14 | [NullConditionalAssignment.cs](src/Primer.Samples/CSharp14/NullConditionalAssignment.cs) |
| `nameof` unbound generics | C# 14 | [NameofUnboundGeneric.cs](src/Primer.Samples/CSharp14/NameofUnboundGeneric.cs) |
| Implicit span conversions | C# 14 | [ImplicitSpanConversions.cs](src/Primer.Samples/CSharp14/ImplicitSpanConversions.cs) |
| Lambda parameter modifiers | C# 14 | [LambdaParameterModifiers.cs](src/Primer.Samples/CSharp14/LambdaParameterModifiers.cs) |
| Partial constructors and events | C# 14 | [PartialMembers.cs](src/Primer.Samples/CSharp14/PartialMembers.cs) |
| User-defined compound assignment | C# 14 | [UserDefinedCompoundAssignment.cs](src/Primer.Samples/CSharp14/UserDefinedCompoundAssignment.cs) |
| Collection expression arguments | C# 15 | [CollectionExpressionArguments.cs](src/Primer.Samples/CSharp15/CollectionExpressionArguments.cs) |
| Union types | C# 15 | [UnionTypes.cs](src/Primer.Samples/CSharp15/UnionTypes.cs) |
| Closed hierarchies | C# 15 | [ClosedHierarchies.cs](src/Primer.Samples/CSharp15/ClosedHierarchies.cs) |
| Extension indexers | C# 15 | [ExtensionIndexers.cs](src/Primer.Samples/CSharp15/ExtensionIndexers.cs) |
| Labeled `break` / `continue` | C# 15 | [LabeledJumps.cs](src/Primer.Samples/CSharp15/LabeledJumps.cs) |
| Static interface members | C# 15 | [StaticInterfaceMembers.cs](src/Primer.Samples/CSharp15/StaticInterfaceMembers.cs) |
| Memory safety (preview) | C# 15 preview | [MemorySafetyPreview.cs](src/Primer.Preview/MemorySafetyPreview.cs) |
| `TimeProvider` | .NET 8 | [DotNet8Samples.cs](src/Primer.Samples/Runtime/DotNet8Samples.cs) |
| Frozen collections | .NET 8 | [DotNet8Samples.cs](src/Primer.Samples/Runtime/DotNet8Samples.cs) |
| `SearchValues` | .NET 8 | [DotNet8Samples.cs](src/Primer.Samples/Runtime/DotNet8Samples.cs) |
| `Random.Shuffle` / `GetItems` | .NET 8 | [DotNet8Samples.cs](src/Primer.Samples/Runtime/DotNet8Samples.cs) |
| Keyed DI | .NET 8 | [DotNet8Samples.cs](src/Primer.Samples/Runtime/DotNet8Samples.cs) |
| `Task.WhenEach` | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| LINQ `CountBy` / `AggregateBy` / `Index` | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| `OrderedDictionary<TKey,TValue>` | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| `ReadOnlySet<T>` | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| `Base64Url` | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| `Guid.CreateVersion7` | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| HybridCache | .NET 9 | [DotNet9Samples.cs](src/Primer.Samples/Runtime/DotNet9Samples.cs) |
| TensorPrimitives / Tensor | .NET 9 | [AiAndTensorSamples.cs](src/Primer.Samples/Runtime/AiAndTensorSamples.cs) |
| Numeric string ordering | .NET 10 | [DotNet10Samples.cs](src/Primer.Samples/Runtime/DotNet10Samples.cs) |
| JSON duplicate / strict options | .NET 10 | [DotNet10Samples.cs](src/Primer.Samples/Runtime/DotNet10Samples.cs) |
| `WebSocketStream` | .NET 10 | [DotNet10Samples.cs](src/Primer.Samples/Runtime/DotNet10Samples.cs) |
| File-based apps | .NET 10 | [file-based/](file-based/) |
| LINQ `LeftJoin` / `RightJoin` / `FullJoin` | .NET 11 | [DotNet11Samples.cs](src/Primer.Samples/Runtime/DotNet11Samples.cs) |
| In-memory stream adapters | .NET 11 | [DotNet11Samples.cs](src/Primer.Samples/Runtime/DotNet11Samples.cs) |
| Zstandard | .NET 11 | [DotNet11Samples.cs](src/Primer.Samples/Runtime/DotNet11Samples.cs) |
| `EqualityComparer.Create` | .NET 11 | [DotNet11Samples.cs](src/Primer.Samples/Runtime/DotNet11Samples.cs) |
| JSON union serialization | .NET 11 | [DotNet11Samples.cs](src/Primer.Samples/Runtime/DotNet11Samples.cs) |
| `Microsoft.Extensions.AI` | .NET 9+ | [AiAndTensorSamples.cs](src/Primer.Samples/Runtime/AiAndTensorSamples.cs) |
| Minimal APIs, OpenAPI, keyed DI | ASP.NET Core 8–11 | [Program.cs](src/Primer.Web/Program.cs) |
| EF Core complex types, named filters | EF Core 8–10 | [EfCoreSamples.cs](src/Primer.Samples/Data/EfCoreSamples.cs) |
| Aspire app host shape | .NET 8+ | [AspireAppHostSample.cs](src/Primer.Samples/Aspire/AspireAppHostSample.cs) |

## Repository layout

```
src/Primer.Samples     Language, BCL, EF Core, AI, and Aspire notes
src/Primer.Web         Minimal API host used by the integration tests
src/Primer.Benchmarks  BenchmarkDotNet comparisons
src/Primer.Preview     Isolated C# 15 memory-safety preview
tests/Primer.Tests     xUnit tests for samples and HTTP endpoints
file-based/            `dotnet run --file` samples
docs/                  Per-release notes
```

## Sources

Feature lists follow the official Microsoft Learn pages for [C#](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-version-history), [.NET](https://learn.microsoft.com/dotnet/core/whats-new/), [ASP.NET Core](https://learn.microsoft.com/aspnet/core/release-notes/), and [EF Core](https://learn.microsoft.com/ef/core/what-is-new/), plus the [.NET support policy](https://dotnet.microsoft.com/platform/support/policy/dotnet-core).

## License

[MIT](LICENSE) © 2026 Jeffery Olfert

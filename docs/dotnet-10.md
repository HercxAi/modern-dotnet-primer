# .NET 10 runtime, libraries, and SDK

Released November 2025. Official notes: [What's new in .NET 10](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview). .NET 10 is the current LTS release.

## Numeric string ordering

**Why it matters:** `"Windows 8"` sorts before `"Windows 10"` with `CompareOptions.NumericOrdering`.

## System.Text.Json strictness

**Why it matters:** `AllowDuplicateProperties = false` and `JsonSerializerOptions.Strict` reject ambiguous payloads. `PipeReader` deserialization avoids an extra stream copy.

## WebSocketStream

**Why it matters:** a `WebSocket` can be consumed as a `Stream`.

## File-based apps

**Why it matters:** `dotnet run --file hello.cs` runs a single file. `#:package`, `#:property`, and `#:include` scale the script without a `.csproj`.

Samples: [DotNet10Samples.cs](../src/Primer.Samples/Runtime/DotNet10Samples.cs), [file-based/](../file-based/)

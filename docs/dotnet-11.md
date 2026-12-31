# .NET 11 runtime and libraries

Released 10 November 2026. Official notes: [What's new in .NET 11](https://learn.microsoft.com/dotnet/core/whats-new/).

## LINQ outer joins

**Why it matters:** `LeftJoin`, `RightJoin`, and `FullJoin` return tuples, so unmatched rows stay visible.

## In-memory stream adapters

**Why it matters:** `StringStream`, `ReadOnlyMemoryStream`, and `WritableMemoryStream` wrap existing buffers without copying into `MemoryStream`.

## Zstandard

**Why it matters:** `ZstandardStream` sits beside Deflate, GZip, and Brotli in `System.IO.Compression`.

## Collections and randomness

**Why it matters:** `BitArray` accepts spans, `PopCount` counts set bits, `EqualityComparer.Create` builds a comparer from a key selector, and `Random.NextInteger<T>` works for any binary integer.

## JSON unions

**Why it matters:** a C# union serializes as the active case, with no `$type` wrapper.

## Process helpers

**Why it matters:** `Process.RunAndCaptureTextAsync` replaces manual stdout/stderr plumbing.

Samples: [DotNet11Samples.cs](../src/Primer.Samples/Runtime/DotNet11Samples.cs)

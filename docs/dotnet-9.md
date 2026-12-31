# .NET 9 runtime and libraries

Released November 2024. Official notes: [What's new in .NET 9](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/overview). .NET 9 left support on 10 November 2026.

## Task.WhenEach

**Why it matters:** `await foreach` consumes tasks as they finish, replacing `Task.WaitAny` loops.

## LINQ CountBy, AggregateBy, and Index

**Why it matters:** frequency and grouped aggregation no longer allocate intermediate `GroupBy` groups.

## OrderedDictionary and ReadOnlySet

**Why it matters:** generic insertion-ordered maps and read-only set wrappers are in the box.

## Base64Url and Guid version 7

**Why it matters:** URL-safe Base64 and time-ordered GUIDs are first-class APIs.

## HybridCache

**Why it matters:** one API covers memory and distributed cache and protects against stampedes.

## System.Text.Json schema and nullable annotations

**Why it matters:** you can export a schema from a type and honor nullable reference annotations.

## Tensor and expanded TensorPrimitives

**Why it matters:** multidimensional tensors and SIMD span math support local AI workloads.

Samples: [DotNet9Samples.cs](../src/Primer.Samples/Runtime/DotNet9Samples.cs), [AiAndTensorSamples.cs](../src/Primer.Samples/Runtime/AiAndTensorSamples.cs)

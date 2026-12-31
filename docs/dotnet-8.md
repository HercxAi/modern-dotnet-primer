# .NET 8 runtime and libraries

Released November 2023. Official notes: [What's new in .NET 8](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-8/overview). .NET 8 left support on 10 November 2026; the APIs remain in later runtimes.

## TimeProvider

**Why it matters:** time-dependent code becomes testable. `FakeTimeProvider` advances `Task.Delay` without waiting.

## Frozen collections

**Why it matters:** `FrozenDictionary<TKey,TValue>` spends more time building so repeated lookups are faster than `Dictionary`.

## SearchValues

**Why it matters:** `IndexOfAny` tables are built once and reused from a `static readonly` field.

## Random.GetItems and Shuffle

**Why it matters:** sampling and shuffling no longer need hand-written Fisher–Yates loops.

## Keyed DI

**Why it matters:** two implementations of the same interface can be registered under different keys.

## TensorPrimitives

**Why it matters:** span math for AI workloads landed in `System.Numerics.Tensors`.

Samples: [DotNet8Samples.cs](../src/Primer.Samples/Runtime/DotNet8Samples.cs)

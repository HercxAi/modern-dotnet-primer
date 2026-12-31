# C# 13

Released November 2024 with .NET 9. Official notes: [What's new in C# 13](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-13).

## `params` collections

**Why it matters:** `params` accepts spans, lists, and collection interfaces, so call sites need not allocate an array.

Samples: [ParamsCollections.cs](../src/Primer.Samples/CSharp13/ParamsCollections.cs)

## `Lock` type

**Why it matters:** `lock (gate)` on `System.Threading.Lock` uses `EnterScope` instead of `Monitor`.

Samples: [LockType.cs](../src/Primer.Samples/CSharp13/LockType.cs)

## `\e` escape

**Why it matters:** ANSI sequences can use `\e` instead of the ambiguous `\x1b` form.

Samples: [EscapeSequence.cs](../src/Primer.Samples/CSharp13/EscapeSequence.cs)

## Method-group natural type

**Why it matters:** overload resolution prunes inapplicable candidates earlier, so method groups infer delegate types more reliably.

Samples: [MethodGroupNaturalType.cs](../src/Primer.Samples/CSharp13/MethodGroupNaturalType.cs)

## Index from the end in object initializers

**Why it matters:** `[^1] = 0` works inside an initializer.

Samples: [IndexFromEndInitializers.cs](../src/Primer.Samples/CSharp13/IndexFromEndInitializers.cs)

## `ref` locals in async methods and iterators

**Why it matters:** `Span<T>` can live in async and iterator methods when it does not cross `await` or `yield`.

Samples: [RefInAsyncAndIterators.cs](../src/Primer.Samples/CSharp13/RefInAsyncAndIterators.cs)

## `ref struct` interfaces and `allows ref struct`

**Why it matters:** Span-like types can implement interfaces and flow through generic algorithms without boxing.

Samples: [RefStructInterfaces.cs](../src/Primer.Samples/CSharp13/RefStructInterfaces.cs), [AllowsRefStruct.cs](../src/Primer.Samples/CSharp13/AllowsRefStruct.cs)

## Partial properties and indexers

**Why it matters:** generators can declare the contract while handwritten code supplies the accessors.

Samples: [PartialProperties.cs](../src/Primer.Samples/CSharp13/PartialProperties.cs)

## Overload resolution priority

**Why it matters:** a library can add a better overload and have recompiled callers pick it.

Samples: [OverloadResolutionPriority.cs](../src/Primer.Samples/CSharp13/OverloadResolutionPriority.cs)

The `field` keyword was a C# 13 preview and shipped in C# 14.

# C# 15

Released 10 November 2026 with .NET 11. Official notes: [What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15).

C# 15 is the default language for `net11.0`. Memory safety remains a preview feature and lives in `src/Primer.Preview`.

## Collection expression arguments

**Why it matters:** `[with(capacity: 8), ..values]` passes constructor arguments without leaving collection-expression syntax.

Samples: [CollectionExpressionArguments.cs](../src/Primer.Samples/CSharp15/CollectionExpressionArguments.cs)

## Union types

**Why it matters:** a value can be one of a declared set of cases, and `switch` expressions are checked for exhaustiveness.

Samples: [UnionTypes.cs](../src/Primer.Samples/CSharp15/UnionTypes.cs)

## Closed hierarchies

**Why it matters:** a `closed` base type fixes its direct descendants to the declaring assembly, so switches need no default arm.

Samples: [ClosedHierarchies.cs](../src/Primer.Samples/CSharp15/ClosedHierarchies.cs)

## Extension indexers

**Why it matters:** you can add `sequence[2]` to a type you do not own.

Samples: [ExtensionIndexers.cs](../src/Primer.Samples/CSharp15/ExtensionIndexers.cs)

## Labeled `break` and `continue`

**Why it matters:** nested loops can name the outer loop instead of using a flag or `goto`.

Samples: [LabeledJumps.cs](../src/Primer.Samples/CSharp15/LabeledJumps.cs)

## Non-virtual static interface members

**Why it matters:** an interface can expose a static helper without requiring every implementer to redeclare it.

Samples: [StaticInterfaceMembers.cs](../src/Primer.Samples/CSharp15/StaticInterfaceMembers.cs)

## Memory safety (preview)

**Why it matters:** the language is moving the `unsafe` obligation onto operations that actually access unmanaged memory.

Build separately: `dotnet build src/Primer.Preview/Primer.Preview.csproj`

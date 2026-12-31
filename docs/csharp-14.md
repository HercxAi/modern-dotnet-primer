# C# 14

Released November 2025 with .NET 10. Official notes: [What's new in C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14).

## Extension members

**Why it matters:** extensions can declare instance properties, static members, and operators, so `sequence.IsEmpty` reads like a real member.

Samples: [ExtensionMembers.cs](../src/Primer.Samples/CSharp14/ExtensionMembers.cs)

## `field` keyword

**Why it matters:** a property can validate or normalize through the compiler-synthesized backing field.

**Before:** declare `_message` and write both accessors.  
**After:** `set => field = value ?? throw ...`.

Samples: [FieldKeyword.cs](../src/Primer.Samples/CSharp14/FieldKeyword.cs)

## Null-conditional assignment

**Why it matters:** `customer?.Order = value` evaluates the right-hand side only when `customer` is non-null.

Samples: [NullConditionalAssignment.cs](../src/Primer.Samples/CSharp14/NullConditionalAssignment.cs)

## `nameof` unbound generics

**Why it matters:** `nameof(List<>)` returns `List` without a dummy type argument.

Samples: [NameofUnboundGeneric.cs](../src/Primer.Samples/CSharp14/NameofUnboundGeneric.cs)

## Implicit span conversions

**Why it matters:** arrays and strings flow into `ReadOnlySpan<T>` APIs with less ceremony.

Samples: [ImplicitSpanConversions.cs](../src/Primer.Samples/CSharp14/ImplicitSpanConversions.cs)

## Lambda parameter modifiers

**Why it matters:** `(text, out result) => ...` no longer needs explicit parameter types.

Samples: [LambdaParameterModifiers.cs](../src/Primer.Samples/CSharp14/LambdaParameterModifiers.cs)

## Partial constructors and events

**Why it matters:** generators can declare construction and event contracts.

Samples: [PartialMembers.cs](../src/Primer.Samples/CSharp14/PartialMembers.cs)

## User-defined compound assignment

**Why it matters:** mutable numeric types can implement `+=` and `++` in place.

Samples: [UserDefinedCompoundAssignment.cs](../src/Primer.Samples/CSharp14/UserDefinedCompoundAssignment.cs)

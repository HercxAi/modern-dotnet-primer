# C# 12

Released November 2023 with .NET 8. Official notes: [What's new in C# 12](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-12).

## Primary constructors

**Why it matters:** constructor parameters are in scope for the whole type, so services and small models lose the field-assignment boilerplate.

**Before:** a constructor assigns `_name = name`.  
**After:** `public sealed class Greeter(string name)`.

Samples: [PrimaryConstructors.cs](../src/Primer.Samples/CSharp12/PrimaryConstructors.cs)

## Collection expressions

**Why it matters:** `[1, 2, ..rest]` builds arrays, lists, spans, and sets with one syntax.

Samples: [CollectionExpressions.cs](../src/Primer.Samples/CSharp12/CollectionExpressions.cs)

## Inline arrays

**Why it matters:** a struct can hold a fixed buffer without unsafe `fixed` fields.

Samples: [InlineArrays.cs](../src/Primer.Samples/CSharp12/InlineArrays.cs)

## Default lambda parameters

**Why it matters:** callbacks can expose optional arguments the same way methods do.

Samples: [DefaultLambdaParameters.cs](../src/Primer.Samples/CSharp12/DefaultLambdaParameters.cs)

## `ref readonly` parameters

**Why it matters:** an API can require a readonly alias to an existing variable and avoid copying large structs.

Samples: [RefReadonlyParameters.cs](../src/Primer.Samples/CSharp12/RefReadonlyParameters.cs)

## Alias any type

**Why it matters:** `using Point2D = (int X, int Y);` names tuples, arrays, and constructed generics.

Samples: [AliasAnyType.cs](../src/Primer.Samples/CSharp12/AliasAnyType.cs)

## Experimental attribute

**Why it matters:** preview APIs compile, and callers must suppress a diagnostic ID before they depend on them.

Samples: [ExperimentalAttributeSamples.cs](../src/Primer.Samples/CSharp12/ExperimentalAttributeSamples.cs)

Interceptors shipped as a C# 12 preview and are omitted from the main build.

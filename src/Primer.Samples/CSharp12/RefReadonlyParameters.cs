namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 <c>ref readonly</c> parameters.
/// Why it matters: APIs can require a readonly alias to an existing variable,
/// which avoids defensive copies of large structs and documents intent better than <c>in</c>.
/// </summary>
public static class RefReadonlyParameters
{
    public static long Example1_PassVariable()
    {
        var value = new LargeStruct(10, 20, 30, 40);
        return Sum(in value);
    }

    public static long Example2_InArgumentStillWorks()
    {
        var value = new LargeStruct(1, 2, 3, 4);
        return Sum(in value);
    }

    public static long Example3_TemporaryFromExpression()
    {
        LargeStruct temporary = new(5, 5, 5, 5);
        return Sum(in temporary);
    }

    public static bool Example4_DoesNotMutateCaller()
    {
        var value = new LargeStruct(1, 1, 1, 1);
        _ = Sum(in value);
        return value.A == 1;
    }

    public static long Sum(ref readonly LargeStruct value) =>
        value.A + value.B + value.C + value.D;
}

public readonly struct LargeStruct(long a, long b, long c, long d)
{
    public long A { get; } = a;
    public long B { get; } = b;
    public long C { get; } = c;
    public long D { get; } = d;
}

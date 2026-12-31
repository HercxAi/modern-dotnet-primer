using System.Runtime.CompilerServices;

namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 inline arrays.
/// Why it matters: a struct can hold a fixed-size buffer without unsafe fixed buffers,
/// which is useful for stack-only parsers, SIMD scratch space, and interop layouts.
/// </summary>
public static class InlineArrays
{
    public static int Example1_IndexerAndLength()
    {
        var buffer = new FourInts();
        buffer[0] = 10;
        buffer[1] = 20;
        buffer[2] = 30;
        buffer[3] = 40;
        return buffer[0] + buffer[3] + buffer.Length;
    }

    public static int Example2_Foreach()
    {
        var buffer = new FourInts();
        buffer[0] = 1;
        buffer[1] = 2;
        buffer[2] = 3;
        buffer[3] = 4;

        var sum = 0;
        foreach (var value in buffer)
        {
            sum += value;
        }

        return sum;
    }

    public static int Example3_AsSpan()
    {
        var buffer = new FourInts();
        Span<int> span = buffer;
        span.Fill(7);
        return span[2];
    }

    public static int Example4_SliceCopy()
    {
        ReadOnlySpan<int> source = [9, 8, 7, 6];
        var buffer = new FourInts();
        source.CopyTo(buffer);
        return buffer[1];
    }
}

[InlineArray(4)]
public struct FourInts
{
    private int _element0;

    public readonly int Length => 4;
}

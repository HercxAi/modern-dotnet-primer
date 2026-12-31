namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 first-class implicit conversions for Span and ReadOnlySpan.
/// Why it matters: arrays, spans, and strings flow into span APIs with less ceremony,
/// and spans can participate as extension receivers more naturally.
/// </summary>
public static class ImplicitSpanConversions
{
    public static int Example1_ArrayToReadOnlySpan()
    {
        int[] values = [1, 2, 3];
        return Sum(values);
    }

    public static int Example2_SpanToReadOnlySpan()
    {
        Span<int> values = [4, 5];
        return Sum(values);
    }

    public static int Example3_StringToReadOnlySpan()
    {
        return CountLetters("dotnet");
    }

    public static int Example4_ExtensionReceiver()
    {
        int[] values = [9, 1, 5];
        return values.MaxValue();
    }

    private static int Sum(ReadOnlySpan<int> values)
    {
        var total = 0;
        foreach (var value in values)
        {
            total += value;
        }

        return total;
    }

    private static int CountLetters(ReadOnlySpan<char> text) => text.Length;
}

public static class SpanExtensions
{
    public static int MaxValue(this ReadOnlySpan<int> values)
    {
        var max = int.MinValue;
        foreach (var value in values)
        {
            if (value > max)
            {
                max = value;
            }
        }

        return max;
    }
}

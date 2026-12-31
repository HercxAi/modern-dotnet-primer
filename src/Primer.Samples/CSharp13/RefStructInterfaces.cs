namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 lets ref structs implement interfaces, used through <c>allows ref struct</c>.
/// Why it matters: Span-like types can participate in generic algorithms
/// without boxing, which keeps high-performance code generic.
/// </summary>
public static class RefStructInterfaces
{
    public static int Example1_GenericSum()
    {
        var counter = new SpanCounter([1, 2, 3, 4]);
        return Sum(counter);
    }

    public static string Example2_GenericDescribe()
    {
        var counter = new SpanCounter([9, 8]);
        return Describe(counter);
    }

    public static int Example3_Empty()
    {
        var counter = new SpanCounter([]);
        return Sum(counter);
    }

    public static int Example4_AllowsRefStructConstraint()
    {
        return Measure(new SpanCounter([5, 5, 5]));
    }

    private static int Sum<T>(T source) where T : ICountable, allows ref struct => source.Count;

    private static string Describe<T>(T source) where T : ICountable, allows ref struct =>
        $"count={source.Count}";

    private static int Measure<T>(T source) where T : ICountable, allows ref struct => source.Count * 2;
}

public interface ICountable
{
    int Count { get; }
}

public ref struct SpanCounter(ReadOnlySpan<int> values) : ICountable
{
    public int Count { get; } = values.Length;
}

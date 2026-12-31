using System.Runtime.CompilerServices;

namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 <c>allows ref struct</c> anti-constraint.
/// Why it matters: generic helpers can accept Span&lt;T&gt; as a type argument
/// while the compiler still enforces ref-safety rules.
/// </summary>
public static class AllowsRefStruct
{
    public static int Example1_SpanArgument()
    {
        Span<int> values = [1, 2, 3];
        return FirstOrDefault(values);
    }

    public static int Example2_ArrayStillWorks()
    {
        int[] values = [7, 8];
        return FirstOrDefault(values.AsSpan());
    }

    public static string Example3_Holder()
    {
        var holder = new Holder<ReadOnlySpan<char>>();
        holder.Set("abc");
        return holder.Length.ToString();
    }

    public static bool Example4_EmptySpan()
    {
        ReadOnlySpan<byte> empty = [];
        return IsEmpty(empty);
    }

    public static int FirstOrDefault(ReadOnlySpan<int> span) =>
        span.IsEmpty ? 0 : span[0];

    public static bool IsEmpty(ReadOnlySpan<byte> span) => span.IsEmpty;

    public static int CountItems<T>(T source) where T : ICountable, allows ref struct => source.Count;
}

public ref struct Holder<T> where T : allows ref struct
{
    private T _value;

    public int Length { get; private set; }

    public void Set(T value)
    {
        _value = value;
        Length = 0;
        if (typeof(T) == typeof(ReadOnlySpan<char>))
        {
            Length = Unsafe.As<T, ReadOnlySpan<char>>(ref _value).Length;
        }
    }
}

namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 user-defined compound assignment and increment operators.
/// Why it matters: mutable numeric or vector types can implement <c>+=</c>
/// in place instead of allocating a new instance for every update.
/// </summary>
public static class UserDefinedCompoundAssignment
{
    public static int Example1_PlusEquals()
    {
        var value = new MutableInt(4);
        value += 6;
        return value.Value;
    }

    public static int Example2_MinusEquals()
    {
        var value = new MutableInt(10);
        value -= 3;
        return value.Value;
    }

    public static int Example3_Increment()
    {
        var value = new MutableInt(1);
        value++;
        ++value;
        return value.Value;
    }

    public static int Example4_Decrement()
    {
        var value = new MutableInt(5);
        value--;
        return value.Value;
    }

    public static int Before_BinaryPlusAllocates()
    {
        var left = new ClassicInt(4);
        var right = left + new ClassicInt(6);
        return right.Value;
    }
}

public sealed class MutableInt(int value)
{
    public int Value { get; private set; } = value;

    public void operator +=(int other) => Value += other;

    public void operator -=(int other) => Value -= other;

    public void operator ++() => Value++;

    public void operator --() => Value--;
}

public readonly struct ClassicInt(int value)
{
    public int Value { get; } = value;

    public static ClassicInt operator +(ClassicInt left, ClassicInt right) =>
        new(left.Value + right.Value);
}

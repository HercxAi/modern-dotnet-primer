namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 recognizes <see cref="System.Threading.Lock"/>.
/// Why it matters: locking a dedicated Lock uses EnterScope instead of Monitor,
/// which is clearer and typically cheaper than locking a random object.
/// </summary>
public static class LockTypeSamples
{
    public static int Example1_LockStatement()
    {
        var counter = new SafeCounter();
        Parallel.For(0, 100, _ => counter.Increment());
        return counter.Value;
    }

    public static bool Example2_EnterScope()
    {
        var gate = new Lock();
        using (gate.EnterScope())
        {
            return gate.IsHeldByCurrentThread;
        }
    }

    public static int Example3_NestedWork()
    {
        var gate = new Lock();
        var value = 0;
        lock (gate)
        {
            value = 41;
            lock (gate)
            {
                value++;
            }
        }

        return value;
    }

    public static string Example4_Before_LockObject()
    {
        var sync = new object();
        var value = 0;
        lock (sync)
        {
            value = 7;
        }

        return value.ToString();
    }
}

public sealed class SafeCounter
{
    private readonly Lock _gate = new();
    private int _value;

    public int Value
    {
        get
        {
            lock (_gate)
            {
                return _value;
            }
        }
    }

    public void Increment()
    {
        lock (_gate)
        {
            _value++;
        }
    }
}

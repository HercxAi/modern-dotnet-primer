namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 implicit <c>^</c> indexers in object initializers.
/// Why it matters: countdown buffers and "last element" setup can be written
/// in the initializer instead of a follow-up block of index assignments.
/// </summary>
public static class IndexFromEndInitializers
{
    public static int[] Example1_CountdownBuffer()
    {
        var timer = new TimerRemaining
        {
            Buffer =
            {
                [^1] = 0,
                [^2] = 1,
                [^3] = 2,
            }
        };
        return timer.Buffer;
    }

    public static int Example2_LastSlotWins()
    {
        var bag = new NumberBag
        {
            Values =
            {
                [0] = 1,
                [^1] = 9,
            }
        };
        return bag.Values[^1];
    }

    public static string Example3_StringSlots()
    {
        var board = new ScoreBoard
        {
            Labels =
            {
                [^1] = "last",
                [^2] = "prev",
            }
        };
        return $"{board.Labels[^2]}|{board.Labels[^1]}";
    }

    public static int[] Before_FrontIndexes()
    {
        var buffer = new int[3];
        buffer[2] = 0;
        buffer[1] = 1;
        buffer[0] = 2;
        return buffer;
    }
}

public sealed class TimerRemaining
{
    public int[] Buffer { get; set; } = new int[3];
}

public sealed class NumberBag
{
    public int[] Values { get; set; } = new int[4];
}

public sealed class ScoreBoard
{
    public string[] Labels { get; set; } = new string[3];
}

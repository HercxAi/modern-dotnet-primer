namespace Primer.Samples.CSharp15;

/// <summary>
/// C# 15 labeled <c>break</c> and <c>continue</c>.
/// Why it matters: nested loops can name the outer loop directly,
/// which replaces flag variables and most <c>goto</c> escape hatches.
/// </summary>
public static class LabeledJumps
{
    public static string Example1_BreakOuter()
    {
        var grid = new Grid(3, 3);
        grid[1, 1] = Cell.Goal;
        var found = "none";

        outer: for (var row = 0; row < grid.Height; row++)
        {
            for (var column = 0; column < grid.Width; column++)
            {
                if (grid[row, column] == Cell.Goal)
                {
                    found = $"{row},{column}";
                    break outer;
                }
            }
        }

        return found;
    }

    public static int Example2_ContinueOuter()
    {
        var visited = 0;
        outer: for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                if (column == 1)
                {
                    continue outer;
                }

                visited++;
            }
        }

        return visited;
    }

    public static int Example3_BreakFromSwitchInsideLoop()
    {
        var hits = 0;
        loop: for (var i = 0; i < 5; i++)
        {
            switch (i)
            {
                case 3:
                    break loop;
                default:
                    hits++;
                    break;
            }
        }

        return hits;
    }

    public static int Before_FlagVariable()
    {
        var found = false;
        var value = -1;
        for (var row = 0; row < 3 && !found; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                if (row == 1 && column == 1)
                {
                    value = 11;
                    found = true;
                    break;
                }
            }
        }

        return value;
    }
}

public enum Cell
{
    Empty,
    Blocked,
    Goal,
}

public sealed class Grid(int height, int width)
{
    private readonly Cell[,] _cells = new Cell[height, width];

    public int Height { get; } = height;
    public int Width { get; } = width;

    public Cell this[int row, int column]
    {
        get => _cells[row, column];
        set => _cells[row, column] = value;
    }
}

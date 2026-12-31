namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 method-group natural type improvements.
/// Why it matters: overload resolution prunes inapplicable candidates earlier,
/// so common generic method groups infer a delegate type more reliably.
/// </summary>
public static class MethodGroupNaturalType
{
    public static int Example1_InferActionFromOverloads()
    {
        var captured = 0;
        Action<int> write = n => captured = n;
        write(12);
        return captured;
    }

    public static string Example2_GenericMethodGroup()
    {
        Func<int, string> format = Format;
        return format(42);
    }

    public static int Example3_ChooseNonGenericOverload()
    {
        Func<string, int> parse = Parse;
        return parse("15");
    }

    public static bool Example4_DelegateEqualityShape()
    {
        Func<int, int> twice = Double;
        return twice(8) == 16;
    }

    private static string Format<T>(T value) => value?.ToString() ?? string.Empty;

    private static int Parse(string text) => int.Parse(text);

    private static int Parse(ReadOnlySpan<char> text) => int.Parse(text);

    private static int Double(int value) => value * 2;
}

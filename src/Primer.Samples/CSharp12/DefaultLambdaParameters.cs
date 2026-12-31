namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 default parameter values on lambdas.
/// Why it matters: callbacks and local strategies can expose optional knobs
/// without wrapping every call site in a helper overload.
/// </summary>
public static class DefaultLambdaParameters
{
    public static int Example1_DefaultIncrement()
    {
        var increment = (int value, int by = 1) => value + by;
        return increment(10);
    }

    public static int Example2_OverrideDefault()
    {
        var increment = (int value, int by = 1) => value + by;
        return increment(10, 5);
    }

    public static string Example3_OptionalFormatter()
    {
        var format = (string text, bool upper = false) => upper ? text.ToUpperInvariant() : text;
        return $"{format("Ada")}|{format("Ada", true)}";
    }

    public static int Example4_PassedAsDelegate()
    {
        Scaler scaler = (int n, int scale = 2) => n * scale;
        return Apply(scaler, 6);
    }

    private static int Apply(Scaler scaler, int value) => scaler(value);

    private delegate int Scaler(int value, int scale = 2);
}

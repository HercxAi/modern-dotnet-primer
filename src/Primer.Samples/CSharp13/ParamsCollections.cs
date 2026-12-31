namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 params collections.
/// Why it matters: params is no longer limited to arrays, so APIs can accept
/// spans or lists without forcing a heap allocation at every call site.
/// </summary>
public static class ParamsCollections
{
    public static string Example1_ParamsSpan() => Join(1, 2, 3);

    public static string Example2_ParamsList() => JoinList("a", "b", "c");

    public static string Example3_ParamsEnumerableInterface() => JoinEnumerable("x", "y");

    public static int Example4_EmptyParams() => Sum();

    public static int Example5_ExistingSpan()
    {
        ReadOnlySpan<int> values = [4, 5, 6];
        return Sum(values);
    }

    public static string Before_ParamsArray(params int[] values) => string.Join(",", values);

    public static string Join(params ReadOnlySpan<int> values)
    {
        var parts = new string[values.Length];
        for (var i = 0; i < values.Length; i++)
        {
            parts[i] = values[i].ToString();
        }

        return string.Join(",", parts);
    }

    public static string JoinList(params List<string> values) => string.Join(",", values);

    public static string JoinEnumerable(params IEnumerable<string> values) => string.Join(",", values);

    public static int Sum(params ReadOnlySpan<int> values)
    {
        var total = 0;
        foreach (var value in values)
        {
            total += value;
        }

        return total;
    }
}

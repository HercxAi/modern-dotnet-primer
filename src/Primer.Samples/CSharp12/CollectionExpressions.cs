namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 collection expressions and the spread element.
/// Why it matters: one syntax builds arrays, spans, lists, and immutable collections,
/// and <c>..</c> concatenates sequences without extra LINQ allocations in many cases.
/// </summary>
public static class CollectionExpressions
{
    public static int[] Example1_ArrayLiteral() => [1, 2, 3, 4];

    public static List<string> Example2_ListLiteral() => ["red", "green", "blue"];

    public static int[] Example3_Spread()
    {
        int[] left = [1, 2];
        int[] right = [3, 4];
        return [.. left, 0, .. right];
    }

    public static ReadOnlySpan<char> Example4_SpanFromLiteral()
    {
        ReadOnlySpan<char> vowels = ['a', 'e', 'i', 'o', 'u'];
        return vowels;
    }

    public static int Example5_EmptyAndTargetTyping()
    {
        List<int> empty = [];
        HashSet<int> set = [1, 2, 2, 3];
        return empty.Count + set.Count;
    }

    public static int[] Before_ClassicInitialization()
    {
        return new[] { 1, 2, 3, 4 };
    }
}

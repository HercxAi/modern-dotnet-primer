namespace Primer.Samples.CSharp15;

/// <summary>
/// C# 15 collection expression arguments via <c>with(...)</c>.
/// Why it matters: you can pass capacity or a comparer without leaving
/// collection-expression syntax for a constructor call.
/// </summary>
public static class CollectionExpressionArguments
{
    public static int Example1_ListCapacity()
    {
        string[] values = ["one", "two", "three"];
        List<string> names = [with(capacity: values.Length * 2), .. values];
        return names.Capacity;
    }

    public static int Example2_HashSetComparer()
    {
        HashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), "Hello", "HELLO", "hello"];
        return set.Count;
    }

    public static int Example3_DictionaryComparer()
    {
        Dictionary<string, int> map = new(StringComparer.OrdinalIgnoreCase) { ["A"] = 1 };
        map["a"] = 2;
        HashSet<string> withComparer = [with(comparer: StringComparer.OrdinalIgnoreCase), "A", "a"];
        return map.Count + withComparer.Count;
    }

    public static int Example4_EmptyWithCapacity()
    {
        List<int> values = [with(capacity: 16)];
        return values.Capacity;
    }

    public static int Before_ConstructorThenAdd()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Hello", "HELLO" };
        return set.Count;
    }
}

namespace Primer.Samples.CSharp15;

/// <summary>
/// C# 15 extension indexers.
/// Why it matters: you can add <c>this[...]</c> access to a type you do not own,
/// so sequence helpers can read like members of the receiver.
/// </summary>
public static class ExtensionIndexers
{
    public static int Example1_EnumerableIndex()
    {
        IEnumerable<int> numbers = Enumerable.Range(1, 10);
        return numbers[2];
    }

    public static char Example2_StringRuneSafeIndex()
    {
        return "dotnet"[1];
    }

    public static int Example3_LastElement()
    {
        IEnumerable<int> numbers = [4, 5, 6];
        return numbers[^1];
    }

    public static string Example4_DictionaryFallback()
    {
        Dictionary<string, int> map = new() { ["a"] = 1 };
        return map.GetOrZero("missing").ToString();
    }
}

public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);

        public int this[Index index]
        {
            get
            {
                var list = sequence as IReadOnlyList<int> ?? sequence.ToArray();
                return list[index];
            }
        }
    }

    extension(string text)
    {
        public char this[int index] => text[index];
    }

    extension(Dictionary<string, int> map)
    {
        public int GetOrZero(string key) => map.GetValueOrDefault(key);
    }
}

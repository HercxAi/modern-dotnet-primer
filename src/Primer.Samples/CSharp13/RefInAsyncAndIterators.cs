namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 allows ref locals and ref structs in async methods and iterators,
/// as long as they do not cross an await or yield boundary.
/// Why it matters: parsers and pipelines can use Span inside async/iterator
/// methods without dropping down to older workarounds.
/// </summary>
public static class RefInAsyncAndIterators
{
    public static async Task<int> Example1_SpanInsideAsync()
    {
        ReadOnlySpan<char> text = "42";
        var value = int.Parse(text);
        await Task.Yield();
        return value;
    }

    public static IEnumerable<int> Example2_SpanInsideIterator()
    {
        ReadOnlySpan<int> values = [1, 2, 3];
        var sum = 0;
        foreach (var value in values)
        {
            sum += value;
        }

        yield return sum;
    }

    public static async Task<string> Example3_RefLocalBeforeAwait()
    {
        var number = 10;
        ref int alias = ref number;
        alias += 5;
        await Task.Yield();
        return number.ToString();
    }

    public static IEnumerable<string> Example4_SafeYieldAfterSpanUse()
    {
        ReadOnlySpan<char> token = "ok";
        var copy = token.ToString();
        yield return copy;
    }
}

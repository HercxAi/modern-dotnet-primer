using System.Buffers;
using BenchmarkDotNet.Attributes;

namespace Primer.Benchmarks;

/// <summary>
/// .NET 8 SearchValues precomputes IndexOfAny tables so hot loops do not rebuild them.
/// </summary>
[MemoryDiagnoser]
public class SearchValuesBenchmarks
{
    private static readonly SearchValues<char> Letters =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");

    private string _text = null!;

    [GlobalSetup]
    public void Setup() => _text = new string('-', 200) + "Z" + new string('-', 200);

    [Benchmark(Baseline = true)]
    public int IndexOfAnyChars() => _text.AsSpan().IndexOfAny("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");

    [Benchmark]
    public int IndexOfAnySearchValues() => _text.AsSpan().IndexOfAny(Letters);
}

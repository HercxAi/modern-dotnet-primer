using System.Collections.Frozen;
using BenchmarkDotNet.Attributes;

namespace Primer.Benchmarks;

/// <summary>
/// .NET 8 FrozenDictionary is optimized for repeated lookups after a one-time build.
/// </summary>
[MemoryDiagnoser]
public class FrozenDictionaryBenchmarks
{
    private Dictionary<string, int> _dictionary = null!;
    private FrozenDictionary<string, int> _frozen = null!;
    private string[] _keys = null!;

    [GlobalSetup]
    public void Setup()
    {
        _keys = Enumerable.Range(0, 256).Select(i => $"key-{i}").ToArray();
        _dictionary = _keys.ToDictionary(key => key, key => key.Length);
        _frozen = _dictionary.ToFrozenDictionary();
    }

    [Benchmark(Baseline = true)]
    public int DictionaryLookup()
    {
        var hits = 0;
        foreach (var key in _keys)
        {
            if (_dictionary.TryGetValue(key, out _))
            {
                hits++;
            }
        }

        return hits;
    }

    [Benchmark]
    public int FrozenLookup()
    {
        var hits = 0;
        foreach (var key in _keys)
        {
            if (_frozen.TryGetValue(key, out _))
            {
                hits++;
            }
        }

        return hits;
    }
}

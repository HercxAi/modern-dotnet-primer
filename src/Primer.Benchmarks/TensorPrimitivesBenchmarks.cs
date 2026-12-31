using System.Numerics.Tensors;
using BenchmarkDotNet.Attributes;

namespace Primer.Benchmarks;

/// <summary>
/// .NET 9 expanded TensorPrimitives to SIMD-friendly span math used by AI workloads.
/// </summary>
[MemoryDiagnoser]
public class TensorPrimitivesBenchmarks
{
    private float[] _left = null!;
    private float[] _right = null!;
    private float[] _destination = null!;

    [GlobalSetup]
    public void Setup()
    {
        _left = Enumerable.Range(0, 1024).Select(i => (float)i).ToArray();
        _right = Enumerable.Range(0, 1024).Select(i => (float)(i * 2)).ToArray();
        _destination = new float[1024];
    }

    [Benchmark(Baseline = true)]
    public float ScalarAdd()
    {
        var sum = 0f;
        for (var i = 0; i < _left.Length; i++)
        {
            _destination[i] = _left[i] + _right[i];
            sum += _destination[i];
        }

        return sum;
    }

    [Benchmark]
    public float TensorAdd()
    {
        TensorPrimitives.Add(_left, _right, _destination);
        return TensorPrimitives.Sum(_destination);
    }
}

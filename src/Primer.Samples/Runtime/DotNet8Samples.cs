using System.Buffers;
using System.Collections.Frozen;
using System.Numerics.Tensors;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Primer.Samples.Runtime;

/// <summary>
/// Runtime and BCL features introduced with .NET 8.
/// </summary>
public static class DotNet8Samples
{
    public static DateTimeOffset Example_TimeProviderUtc(TimeProvider clock) => clock.GetUtcNow();

    public static async Task<string> Example_FakeTimeAdvancesDelay()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var delay = Task.Delay(TimeSpan.FromMinutes(5), clock);
        clock.Advance(TimeSpan.FromMinutes(5));
        await delay;
        return clock.GetUtcNow().ToString("O");
    }

    public static long Example_TimeProviderElapsed()
    {
        var start = TimeProvider.System.GetTimestamp();
        var end = TimeProvider.System.GetTimestamp();
        return (long)TimeProvider.System.GetElapsedTime(start, end).TotalMilliseconds;
    }

    public static bool Example_FrozenDictionaryLookup()
    {
        FrozenDictionary<string, int> map = new Dictionary<string, int>
        {
            ["GET"] = 1,
            ["POST"] = 2,
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

        return map.TryGetValue("get", out var value) && value == 1;
    }

    public static bool Example_FrozenSetContains()
    {
        FrozenSet<string> verbs = new[] { "GET", "POST", "PUT" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
        return verbs.Contains("put") && !verbs.Contains("PATCH");
    }

    public static int Example_FrozenDictionaryCount()
    {
        FrozenDictionary<int, string> codes = new Dictionary<int, string>
        {
            [200] = "OK",
            [404] = "Not Found",
        }.ToFrozenDictionary();
        return codes.Count;
    }

    private static readonly SearchValues<char> AsciiLettersOrDigits =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789");

    public static int Example_SearchValuesIndexOfAny()
    {
        ReadOnlySpan<char> text = "---abc";
        return text.IndexOfAny(AsciiLettersOrDigits);
    }

    public static int Example_SearchValuesBytes()
    {
        SearchValues<byte> digits = SearchValues.Create("0123456789"u8);
        ReadOnlySpan<byte> payload = "id=42"u8;
        return payload.IndexOfAny(digits);
    }

    public static bool Example_SearchValuesContains()
    {
        ReadOnlySpan<char> text = "xyz";
        return text.IndexOfAny(AsciiLettersOrDigits) >= 0;
    }

    public static int Example_RandomGetItems()
    {
        string[] colors = ["red", "green", "blue", "yellow"];
        return Random.Shared.GetItems(colors, 3).Length;
    }

    public static bool Example_RandomShuffleChangesCopy()
    {
        int[] values = [1, 2, 3, 4, 5, 6, 7, 8];
        var copy = values.ToArray();
        Random.Shared.Shuffle(copy);
        return copy.Order().SequenceEqual(values);
    }

    public static int Example_RandomShuffleSpan()
    {
        Span<int> values = stackalloc int[] { 1, 2, 3, 4 };
        Random.Shared.Shuffle(values);
        return values.Length;
    }

    public static string Example_KeyedDi()
    {
        var services = new ServiceCollection();
        services.AddKeyedSingleton<ICache>("small", new MemoryCacheStub("small"));
        services.AddKeyedSingleton<ICache>("big", new MemoryCacheStub("big"));
        using var provider = services.BuildServiceProvider();
        var small = provider.GetRequiredKeyedService<ICache>("small");
        var big = provider.GetRequiredKeyedService<ICache>("big");
        return $"{small.Name}|{big.Name}";
    }

    public static string Example_KeyedDiResolveByKey()
    {
        var services = new ServiceCollection();
        services.AddKeyedTransient<ICache>("alpha", (_, _) => new MemoryCacheStub("alpha"));
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredKeyedService<ICache>("alpha").Name;
    }

    public static float Example_TensorPrimitivesDotNet8()
    {
        ReadOnlySpan<float> x = [1, 2, 3];
        ReadOnlySpan<float> y = [4, 5, 6];
        Span<float> destination = stackalloc float[3];
        TensorPrimitives.Add(x, y, destination);
        return destination[0] + destination[1] + destination[2];
    }

    public static string Example_Utf8GetBytes()
    {
        Span<byte> buffer = stackalloc byte[16];
        var written = Encoding.UTF8.GetBytes("Hi", buffer);
        return Encoding.UTF8.GetString(buffer[..written]);
    }
}

public interface ICache
{
    string Name { get; }
}

public sealed class MemoryCacheStub(string name) : ICache
{
    public string Name { get; } = name;
}

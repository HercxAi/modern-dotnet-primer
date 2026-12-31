using System.Buffers;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Schema;
using System.Threading.Channels;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace Primer.Samples.Runtime;

/// <summary>
/// Runtime and BCL features introduced with .NET 9.
/// </summary>
public static class DotNet9Samples
{
    public static async Task<int> Example_WhenEachSumsAsCompleted()
    {
        Task<int>[] tasks =
        [
            DelayValue(30, 1),
            DelayValue(10, 2),
            DelayValue(20, 3),
        ];

        var sum = 0;
        await foreach (var finished in Task.WhenEach(tasks))
        {
            sum += await finished;
        }

        return sum;
    }

    public static async Task<int> Example_WhenEachCount()
    {
        var count = 0;
        await foreach (var _ in Task.WhenEach(Task.CompletedTask, Task.CompletedTask))
        {
            count++;
        }

        return count;
    }

    public static string Example_CountBy()
    {
        string[] words = ["dotnet", "csharp", "dotnet", "runtime", "csharp", "dotnet"];
        var winner = words.CountBy(word => word).MaxBy(pair => pair.Value);
        return winner.Key;
    }

    public static int Example_AggregateBy()
    {
        (string Id, int Score)[] data = [("0", 42), ("1", 5), ("1", 10), ("0", 25)];
        return data.AggregateBy(entry => entry.Id, 0, (total, entry) => total + entry.Score)
            .Single(pair => pair.Key == "0")
            .Value;
    }

    public static string Example_Index()
    {
        string[] lines = ["a", "b", "c"];
        return string.Join(",", lines.Index().Select(item => $"{item.Index}:{item.Item}"));
    }

    public static string Example_OrderedDictionary()
    {
        OrderedDictionary<string, int> map = new()
        {
            ["a"] = 1,
            ["b"] = 2,
            ["c"] = 3,
        };
        map.RemoveAt(0);
        map.Insert(0, "e", 5);
        return string.Join(",", map.Select(pair => $"{pair.Key}={pair.Value}"));
    }

    public static int Example_ReadOnlySet()
    {
        HashSet<int> source = [1, 2, 3];
        ReadOnlySet<int> view = new(source);
        source.Add(4);
        return view.Count;
    }

    public static bool Example_PriorityQueueRemove()
    {
        PriorityQueue<string, int> queue = new();
        queue.Enqueue("low", 5);
        queue.Enqueue("high", 1);
        queue.Remove("low", out _, out _);
        queue.Enqueue("low", 0);
        return queue.Dequeue() == "low";
    }

    public static string Example_Base64Url()
    {
        ReadOnlySpan<byte> bytes = "hello?"u8;
        var encoded = Base64Url.EncodeToString(bytes);
        var decoded = Base64Url.DecodeFromChars(encoded);
        return $"{encoded}|{Encoding.UTF8.GetString(decoded)}";
    }

    public static bool Example_GuidVersion7()
    {
        var id = Guid.CreateVersion7();
        return id.Version == 7;
    }

    public static bool Example_GuidVersion7TimestampOrder()
    {
        var first = Guid.CreateVersion7(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var second = Guid.CreateVersion7(new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero));
        return string.CompareOrdinal(first.ToString(), second.ToString()) < 0;
    }

    public static TimeSpan Example_TimeSpanFromMinutesInt() => TimeSpan.FromMinutes(90);

    public static async Task<string> Example_HybridCache()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        await using var provider = services.BuildServiceProvider();
        var cache = provider.GetRequiredService<HybridCache>();
        var hits = 0;
        async ValueTask<string> Load(CancellationToken _)
        {
            hits++;
            await Task.Yield();
            return "payload";
        }

        var first = await cache.GetOrCreateAsync("k", Load);
        var second = await cache.GetOrCreateAsync("k", Load);
        return $"{first}:{second}:{hits}";
    }

    public static string Example_JsonSchemaExporter()
    {
        var schema = JsonSchemaExporter.GetJsonSchemaAsNode(JsonSerializerOptions.Default, typeof(PersonDto));
        return schema["type"]?.ToString() ?? "missing";
    }

    public static PersonDto Example_JsonRespectNullable()
    {
        var options = new JsonSerializerOptions { RespectNullableAnnotations = true };
        return JsonSerializer.Deserialize<PersonDto>("""{"Name":"Ada"}""", options)!;
    }

    public static async Task<int> Example_PrioritizedChannel()
    {
        var channel = Channel.CreateUnboundedPrioritized<int>();
        await channel.Writer.WriteAsync(5);
        await channel.Writer.WriteAsync(1);
        await channel.Writer.WriteAsync(3);
        channel.Writer.Complete();

        var first = await channel.Reader.ReadAsync();
        return first;
    }

    public static int Example_SearchValuesStrings()
    {
        SearchValues<string> values = SearchValues.Create(["GET", "POST"], StringComparison.OrdinalIgnoreCase);
        return "post".AsSpan().IndexOfAny(values);
    }

    private static async Task<int> DelayValue(int delayMs, int value)
    {
        await Task.Delay(delayMs);
        return value;
    }
}

public sealed class PersonDto
{
    public required string Name { get; init; }
}

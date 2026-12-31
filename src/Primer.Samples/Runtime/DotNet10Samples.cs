using System.Globalization;
using System.IO.Pipelines;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Primer.Samples.Runtime;

/// <summary>
/// Runtime and BCL features introduced with .NET 10.
/// </summary>
public static class DotNet10Samples
{
    public static string[] Example_NumericStringOrdering()
    {
        StringComparer comparer = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
        return [.. new[] { "Windows 11", "Windows 8", "Windows 10" }.Order(comparer)];
    }

    public static bool Example_NumericStringEquality()
    {
        StringComparer comparer = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
        return comparer.Equals("02", "2");
    }

    public static HashSet<string> Example_NumericHashSet()
    {
        StringComparer comparer = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
        return new HashSet<string>(comparer) { "007" };
    }

    public static int Example_JsonDuplicateLastWinsByDefault()
    {
        return JsonSerializer.Deserialize<ValueRecord>("""{ "Value": 1, "Value": -1 }""")!.Value;
    }

    public static bool Example_JsonDisallowDuplicates()
    {
        try
        {
            JsonSerializer.Deserialize<ValueRecord>(
                """{ "Value": 1, "Value": -1 }""",
                new JsonSerializerOptions { AllowDuplicateProperties = false });
            return false;
        }
        catch (JsonException)
        {
            return true;
        }
    }

    public static bool Example_JsonStrictRejectsUnmapped()
    {
        try
        {
            JsonSerializer.Deserialize<ValueRecord>("""{ "Value": 1, "Extra": true }""", JsonSerializerOptions.Strict);
            return false;
        }
        catch (JsonException)
        {
            return true;
        }
    }

    public static async Task<int> Example_JsonPipeReader()
    {
        var pipe = new Pipe();
        await pipe.Writer.WriteAsync(Encoding.UTF8.GetBytes("""{"Value":9}"""));
        await pipe.Writer.CompleteAsync();
        var record = await JsonSerializer.DeserializeAsync<ValueRecord>(pipe.Reader);
        await pipe.Reader.CompleteAsync();
        return record!.Value;
    }

    public static bool Example_WebSocketStreamImplementsStream() =>
        typeof(Stream).IsAssignableFrom(typeof(WebSocketStream));

    public static string Example_WebSocketStreamTypeExists() => typeof(WebSocketStream).FullName ?? "missing";

    public static TimeSpan Example_TimeSpanFromMillisecondsSingle() => TimeSpan.FromMilliseconds(1500);

    public static DateOnly Example_IsoWeekToDateOnly() => ISOWeek.ToDateOnly(2026, 1, DayOfWeek.Thursday);
}

public sealed record ValueRecord(int Value);

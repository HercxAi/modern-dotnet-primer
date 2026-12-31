using System.Collections;
using System.Diagnostics;
using System.IO.Compression;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace Primer.Samples.Runtime;

/// <summary>
/// Runtime and BCL features introduced with .NET 11.
/// </summary>
public static class DotNet11Samples
{
    public static string Example_LeftJoin()
    {
        var products = new (string Name, string? Category)[] { ("Laptop", "Electronics"), ("Orphan", null) };
        var categories = new (string Name, string Description)[] { ("Electronics", "Devices") };
        return string.Join(";", products.LeftJoin(categories, p => p.Category, c => c.Name)
            .Select(pair => $"{pair.Outer.Name}:{pair.Inner.Description ?? "none"}"));
    }

    public static string Example_RightJoin()
    {
        var products = new (string Name, string Category)[] { ("Laptop", "Electronics") };
        var categories = new (string Name, string Description)[] { ("Electronics", "Devices"), ("Furniture", "Office") };
        return string.Join(";", products.RightJoin(categories, p => p.Category, c => c.Name)
            .Select(pair => $"{pair.Outer.Name ?? "none"}:{pair.Inner.Description}"));
    }

    public static int Example_FullJoinCount()
    {
        var left = new[] { 1, 2 };
        var right = new[] { 2, 3 };
        return left.FullJoin(right, x => x, y => y).Count();
    }

    public static string Example_TupleJoin()
    {
        var left = new[] { (Id: 1, Name: "Ada") };
        var right = new[] { (Id: 1, Role: "admin") };
        var joined = left.Join(right, l => l.Id, r => r.Id);
        return string.Join(",", joined.Select(pair => $"{pair.Outer.Name}/{pair.Inner.Role}"));
    }

    public static async Task<string> Example_StringStream()
    {
        using Stream stream = new StringStream("hello", Encoding.UTF8);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }

    public static async Task<int> Example_ReadOnlyMemoryStream()
    {
        ReadOnlyMemory<byte> payload = "abcd"u8.ToArray();
        using Stream stream = new ReadOnlyMemoryStream(payload);
        var buffer = new byte[4];
        return await stream.ReadAsync(buffer);
    }

    public static async Task<string> Example_WritableMemoryStream()
    {
        var buffer = new byte[4];
        await using Stream stream = new WritableMemoryStream(buffer);
        await stream.WriteAsync("xyz!"u8.ToArray());
        return Encoding.UTF8.GetString(buffer);
    }

    public static byte[] Example_ZstandardRoundtrip()
    {
        var source = "zstandard payload"u8.ToArray();
        using var compressed = new MemoryStream();
        using (var encoder = new ZstandardStream(compressed, CompressionLevel.SmallestSize, leaveOpen: true))
        {
            encoder.Write(source);
        }

        compressed.Position = 0;
        using var decoder = new ZstandardStream(compressed, CompressionMode.Decompress);
        using var output = new MemoryStream();
        decoder.CopyTo(output);
        return output.ToArray();
    }

    public static int Example_BitArrayFromSpan()
    {
        ReadOnlySpan<byte> bytes = [0b_0000_0011, 0b_1000_0000];
        var bits = new BitArray(bytes);
        return bits.PopCount();
    }

    public static int Example_EqualityComparerCreate()
    {
        var byName = EqualityComparer<(string Name, int Age)>.Create(person => person.Name);
        var set = new HashSet<(string Name, int Age)>(byName)
        {
            ("Alice", 30),
            ("Bob", 25),
            ("Alice", 40),
        };
        return set.Count;
    }

    public static bool Example_RandomGeneric()
    {
        var value = Random.Shared.NextInteger(0, 10);
        var real = Random.Shared.NextBinaryFloat<double>();
        return value is >= 0 and < 10 && real is >= 0 and < 1;
    }

    public static string Example_Decimal32() => Decimal32.Parse("1.5").ToString();

    public static string Example_JsonUnion()
    {
        CSharp15.Reading reading = "hello";
        var json = JsonSerializer.Serialize(reading);
        var copy = JsonSerializer.Deserialize<CSharp15.Reading>(json);
        return $"{json}|{copy.Value}";
    }

    public static async Task<int> Example_ProcessRunAndCapture()
    {
        var result = await Process.RunAndCaptureTextAsync("dotnet", ["--version"]);
        return result.ExitStatus.ExitCode;
    }

    public static bool Example_RuneContains() => "café".Contains(new Rune('é'));

    public static string Example_TryParsePartial()
    {
        var parsed = int.TryParse("123", out var value);
        return $"{parsed}:{value}";
    }
}

using Primer.Samples.Data;
using Primer.Samples.Runtime;

namespace Primer.Tests;

public class RuntimeTests
{
    [Fact]
    public async Task DotNet8_Work()
    {
        Assert.True(DotNet8Samples.Example_TimeProviderUtc(TimeProvider.System) <= DateTimeOffset.UtcNow.AddSeconds(1));
        Assert.StartsWith("2026-01-01T00:05:00", await DotNet8Samples.Example_FakeTimeAdvancesDelay());
        Assert.True(DotNet8Samples.Example_FrozenDictionaryLookup());
        Assert.True(DotNet8Samples.Example_FrozenSetContains());
        Assert.Equal(2, DotNet8Samples.Example_FrozenDictionaryCount());
        Assert.Equal(3, DotNet8Samples.Example_SearchValuesIndexOfAny());
        Assert.Equal(3, DotNet8Samples.Example_SearchValuesBytes());
        Assert.True(DotNet8Samples.Example_SearchValuesContains());
        Assert.Equal(3, DotNet8Samples.Example_RandomGetItems());
        Assert.True(DotNet8Samples.Example_RandomShuffleChangesCopy());
        Assert.Equal("small|big", DotNet8Samples.Example_KeyedDi());
        Assert.Equal("alpha", DotNet8Samples.Example_KeyedDiResolveByKey());
        Assert.Equal(21, DotNet8Samples.Example_TensorPrimitivesDotNet8());
        Assert.Equal("Hi", DotNet8Samples.Example_Utf8GetBytes());
    }

    [Fact]
    public async Task DotNet9_Work()
    {
        Assert.Equal(6, await DotNet9Samples.Example_WhenEachSumsAsCompleted());
        Assert.Equal(2, await DotNet9Samples.Example_WhenEachCount());
        Assert.Equal("dotnet", DotNet9Samples.Example_CountBy());
        Assert.Equal(67, DotNet9Samples.Example_AggregateBy());
        Assert.Equal("0:a,1:b,2:c", DotNet9Samples.Example_Index());
        Assert.Equal("e=5,b=2,c=3", DotNet9Samples.Example_OrderedDictionary());
        Assert.Equal(4, DotNet9Samples.Example_ReadOnlySet());
        Assert.True(DotNet9Samples.Example_PriorityQueueRemove());
        Assert.Contains("|hello?", DotNet9Samples.Example_Base64Url());
        Assert.True(DotNet9Samples.Example_GuidVersion7());
        Assert.True(DotNet9Samples.Example_GuidVersion7TimestampOrder());
        Assert.Equal(TimeSpan.FromMinutes(90), DotNet9Samples.Example_TimeSpanFromMinutesInt());
        Assert.Equal("payload:payload:1", await DotNet9Samples.Example_HybridCache());
        Assert.Contains("object", DotNet9Samples.Example_JsonSchemaExporter());
        Assert.Equal("Ada", DotNet9Samples.Example_JsonRespectNullable().Name);
        Assert.Equal(1, await DotNet9Samples.Example_PrioritizedChannel());
    }

    [Fact]
    public async Task DotNet10_Work()
    {
        Assert.Equal(["Windows 8", "Windows 10", "Windows 11"], DotNet10Samples.Example_NumericStringOrdering());
        Assert.True(DotNet10Samples.Example_NumericStringEquality());
        Assert.Contains("7", DotNet10Samples.Example_NumericHashSet());
        Assert.Equal(-1, DotNet10Samples.Example_JsonDuplicateLastWinsByDefault());
        Assert.True(DotNet10Samples.Example_JsonDisallowDuplicates());
        Assert.True(DotNet10Samples.Example_JsonStrictRejectsUnmapped());
        Assert.Equal(9, await DotNet10Samples.Example_JsonPipeReader());
        Assert.True(DotNet10Samples.Example_WebSocketStreamImplementsStream());
        Assert.Contains("WebSocketStream", DotNet10Samples.Example_WebSocketStreamTypeExists());
        Assert.Equal(TimeSpan.FromMilliseconds(1500), DotNet10Samples.Example_TimeSpanFromMillisecondsSingle());
        Assert.Equal(new DateOnly(2026, 1, 1), DotNet10Samples.Example_IsoWeekToDateOnly());
    }

    [Fact]
    public async Task DotNet11_Work()
    {
        Assert.Equal("Laptop:Devices;Orphan:none", DotNet11Samples.Example_LeftJoin());
        Assert.Contains("Office", DotNet11Samples.Example_RightJoin());
        Assert.Equal(3, DotNet11Samples.Example_FullJoinCount());
        Assert.Equal("Ada/admin", DotNet11Samples.Example_TupleJoin());
        Assert.Equal("hello", await DotNet11Samples.Example_StringStream());
        Assert.Equal(4, await DotNet11Samples.Example_ReadOnlyMemoryStream());
        Assert.Equal("xyz!", await DotNet11Samples.Example_WritableMemoryStream());
        Assert.Equal("zstandard payload"u8.ToArray(), DotNet11Samples.Example_ZstandardRoundtrip());
        Assert.Equal(3, DotNet11Samples.Example_BitArrayFromSpan());
        Assert.Equal(2, DotNet11Samples.Example_EqualityComparerCreate());
        Assert.True(DotNet11Samples.Example_RandomGeneric());
        Assert.Contains("1.5", DotNet11Samples.Example_Decimal32());
        Assert.Equal("\"hello\"|hello", DotNet11Samples.Example_JsonUnion());
        Assert.Equal(0, await DotNet11Samples.Example_ProcessRunAndCapture());
        Assert.True(DotNet11Samples.Example_RuneContains());
        Assert.Equal("True:123", DotNet11Samples.Example_TryParsePartial());
    }

    [Fact]
    public async Task AiAndTensors_Work()
    {
        Assert.InRange(AiAndTensorSamples.Example_CosineSimilarityFloat(), 0.97f, 0.98f);
        Assert.InRange(AiAndTensorSamples.Example_CosineSimilarityDouble(), 0.97, 0.98);
        Assert.Equal(7f, AiAndTensorSamples.Example_TensorPrimitivesSum());
        Assert.Equal(3, AiAndTensorSamples.Example_TensorReshape());
        Assert.Equal(2, AiAndTensorSamples.Example_TensorSlice());
        Assert.Equal(4, AiAndTensorSamples.Example_TensorAdd());
        Assert.Equal("echo:What is AI?", await AiAndTensorSamples.Example_ChatClientAbstraction());
        Assert.Equal("3", await AiAndTensorSamples.Example_ChatHistory());
        Assert.Equal("echo:stream", await AiAndTensorSamples.Example_StreamingChat());
        Assert.Equal("echo:middleware", await AiAndTensorSamples.Example_ChatClientBuilderMiddleware());
    }

    [Fact]
    public async Task EfCore_Work()
    {
        Assert.Equal("Harbor:Seattle", await EfCoreSamples.Example_ComplexType());
        Assert.Equal(2, await EfCoreSamples.Example_PrimitiveCollection());
        Assert.Equal(2, await EfCoreSamples.Example_ExecuteUpdate());
        Assert.Equal(1, await EfCoreSamples.Example_NamedQueryFilters());
        Assert.Equal(2, await EfCoreSamples.Example_IgnoreNamedFilter());
        Assert.Equal("west:5", await EfCoreSamples.Example_JsonColumn());
    }
}

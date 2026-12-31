using Primer.Samples.CSharp13;

namespace Primer.Tests;

public class CSharp13Tests
{
    [Fact]
    public void ParamsCollections_Work()
    {
        Assert.Equal("1,2,3", ParamsCollections.Example1_ParamsSpan());
        Assert.Equal("a,b,c", ParamsCollections.Example2_ParamsList());
        Assert.Equal("x,y", ParamsCollections.Example3_ParamsEnumerableInterface());
        Assert.Equal(0, ParamsCollections.Example4_EmptyParams());
        Assert.Equal(15, ParamsCollections.Example5_ExistingSpan());
    }

    [Fact]
    public void LockType_Work()
    {
        Assert.Equal(100, LockTypeSamples.Example1_LockStatement());
        Assert.True(LockTypeSamples.Example2_EnterScope());
        Assert.Equal(42, LockTypeSamples.Example3_NestedWork());
        Assert.Equal("7", LockTypeSamples.Example4_Before_LockObject());
    }

    [Fact]
    public void EscapeSequence_Work()
    {
        Assert.Equal('\u001b', EscapeSequence.Example1_EscapeChar());
        Assert.Equal("\u001b[0m", EscapeSequence.Example2_AnsiReset());
        Assert.Contains("OK", EscapeSequence.Example3_BoldText());
        Assert.True(EscapeSequence.Example4_MatchesUnicodeEscape());
    }

    [Fact]
    public void MethodGroupNaturalType_Work()
    {
        Assert.Equal(12, MethodGroupNaturalType.Example1_InferActionFromOverloads());
        Assert.Equal("42", MethodGroupNaturalType.Example2_GenericMethodGroup());
        Assert.Equal(15, MethodGroupNaturalType.Example3_ChooseNonGenericOverload());
        Assert.True(MethodGroupNaturalType.Example4_DelegateEqualityShape());
    }

    [Fact]
    public void IndexFromEndInitializers_Work()
    {
        Assert.Equal([2, 1, 0], IndexFromEndInitializers.Example1_CountdownBuffer());
        Assert.Equal(9, IndexFromEndInitializers.Example2_LastSlotWins());
        Assert.Equal("prev|last", IndexFromEndInitializers.Example3_StringSlots());
    }

    [Fact]
    public async Task RefInAsyncAndIterators_Work()
    {
        Assert.Equal(42, await RefInAsyncAndIterators.Example1_SpanInsideAsync());
        Assert.Equal([6], RefInAsyncAndIterators.Example2_SpanInsideIterator());
        Assert.Equal("15", await RefInAsyncAndIterators.Example3_RefLocalBeforeAwait());
        Assert.Equal(["ok"], RefInAsyncAndIterators.Example4_SafeYieldAfterSpanUse());
    }

    [Fact]
    public void RefStructInterfaces_Work()
    {
        Assert.Equal(4, RefStructInterfaces.Example1_GenericSum());
        Assert.Equal("count=2", RefStructInterfaces.Example2_GenericDescribe());
        Assert.Equal(0, RefStructInterfaces.Example3_Empty());
        Assert.Equal(6, RefStructInterfaces.Example4_AllowsRefStructConstraint());
    }

    [Fact]
    public void AllowsRefStruct_Work()
    {
        Assert.Equal(1, AllowsRefStruct.Example1_SpanArgument());
        Assert.Equal(7, AllowsRefStruct.Example2_ArrayStillWorks());
        Assert.Equal("3", AllowsRefStruct.Example3_Holder());
        Assert.True(AllowsRefStruct.Example4_EmptySpan());
    }

    [Fact]
    public void PartialProperties_Work()
    {
        Assert.Equal("Grace", PartialProperties.Example1_PartialProperty());
        Assert.Equal(20, PartialProperties.Example2_PartialIndexer());
        Assert.Equal("alan", PartialProperties.Example3_GeneratorStyleValidation());
        Assert.True(PartialProperties.Example4_PartialIndexerMissingKey());
    }

    [Fact]
    public void OverloadResolutionPriority_Work()
    {
        Assert.Equal("A-B", OverloadResolutionPrioritySamples.Example1_PrefersSpanOverload());
        Assert.Equal("A-B-C", OverloadResolutionPrioritySamples.Example2_StillAcceptsArray());
        Assert.Equal(21, OverloadResolutionPrioritySamples.Example3_NumericPriority());
        Assert.Equal("x-y", OverloadResolutionPrioritySamples.Example4_ExplicitLowerPriorityCall());
    }
}

using Primer.Samples.CSharp15;

namespace Primer.Tests;

public class CSharp15Tests
{
    [Fact]
    public void CollectionExpressionArguments_Work()
    {
        Assert.True(CollectionExpressionArguments.Example1_ListCapacity() >= 6);
        Assert.Equal(1, CollectionExpressionArguments.Example2_HashSetComparer());
        Assert.Equal(2, CollectionExpressionArguments.Example3_DictionaryComparer());
        Assert.Equal(16, CollectionExpressionArguments.Example4_EmptyWithCapacity());
        Assert.Equal(1, CollectionExpressionArguments.Before_ConstructorThenAdd());
    }

    [Fact]
    public void UnionTypes_Work()
    {
        Assert.Equal("Rex", UnionTypes.Example1_PetName());
        Assert.Equal("Keyboard|missing:7", UnionTypes.Example2_ProductLookup());
        Assert.Equal("Cat", UnionTypes.Example3_ImplicitConversion());
        Assert.Equal(42, UnionTypes.Example4_ReadingUnion());
    }

    [Fact]
    public void ClosedHierarchies_Work()
    {
        Assert.Equal("50% open", ClosedHierarchies.Example1_GateState());
        Assert.Equal("closed", ClosedHierarchies.Example2_ClosedGate());
        Assert.Equal("circle:2", ClosedHierarchies.Example3_ShapeAreaLabel());
        Assert.True(ClosedHierarchies.Example4_IsClosedTypeAbstract());
    }

    [Fact]
    public void ExtensionIndexers_Work()
    {
        Assert.Equal(3, ExtensionIndexers.Example1_EnumerableIndex());
        Assert.Equal('o', ExtensionIndexers.Example2_StringRuneSafeIndex());
        Assert.Equal(6, ExtensionIndexers.Example3_LastElement());
        Assert.Equal("0", ExtensionIndexers.Example4_DictionaryFallback());
    }

    [Fact]
    public void LabeledJumps_Work()
    {
        Assert.Equal("1,1", LabeledJumps.Example1_BreakOuter());
        Assert.Equal(3, LabeledJumps.Example2_ContinueOuter());
        Assert.Equal(3, LabeledJumps.Example3_BreakFromSwitchInsideLoop());
        Assert.Equal(11, LabeledJumps.Before_FlagVariable());
    }

    [Fact]
    public void StaticInterfaceMembers_Work()
    {
        Assert.Equal(2.5, StaticInterfaceMembers.Example1_ToMeters());
        Assert.Equal("ABC", StaticInterfaceMembers.Example2_ParseId());
        Assert.Equal(256, StaticInterfaceMembers.Example3_DefaultCapacity());
        Assert.True(StaticInterfaceMembers.Example4_ImplementerStillWorks());
    }
}

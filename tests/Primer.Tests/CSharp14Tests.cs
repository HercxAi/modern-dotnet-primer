using Primer.Samples.CSharp14;

namespace Primer.Tests;

public class CSharp14Tests
{
    [Fact]
    public void ExtensionMembers_Work()
    {
        Assert.True(ExtensionMembers.Example1_InstanceProperty());
        Assert.Equal(2, ExtensionMembers.Example2_InstanceMethodStillWorks());
        Assert.Equal([1, 2, 3], ExtensionMembers.Example3_StaticExtensionMethod());
        Assert.True(ExtensionMembers.Example4_StaticExtensionProperty());
        Assert.Equal([1, 2, 3], ExtensionMembers.Example5_StaticOperator());
    }

    [Fact]
    public void FieldKeyword_Work()
    {
        Assert.Equal("hello", FieldKeyword.Example1_NullGuard());
        Assert.Equal("ada@example.com", FieldKeyword.Example2_NormalizeEmail());
        Assert.Equal("anonymous", FieldKeyword.Example3_LazyConnectionString());
        Assert.Equal("Status", FieldKeyword.Example4_ChangeNotification());
        Assert.Equal("hello", FieldKeyword.Before_ExplicitBackingField());
    }

    [Fact]
    public void NullConditionalAssignment_Work()
    {
        Assert.Equal("keyboard", NullConditionalAssignment.Example1_AssignWhenPresent());
        Assert.False(NullConditionalAssignment.Example2_SkipWhenNull());
        Assert.Equal(5, NullConditionalAssignment.Example3_CompoundAssignment());
        Assert.Equal(9, NullConditionalAssignment.Example4_NullConditionalIndexer());
        Assert.Equal("mouse", NullConditionalAssignment.Before_ExplicitNullCheck(new Customer(), "mouse"));
    }

    [Fact]
    public void NameofUnboundGeneric_Work()
    {
        Assert.Equal("List", NameofUnboundGeneric.Example1_List());
        Assert.Equal("Dictionary", NameofUnboundGeneric.Example2_Dictionary());
        Assert.Equal("List", NameofUnboundGeneric.Example3_ClosedStillWorks());
        Assert.Equal("Box", NameofUnboundGeneric.Example4_CustomGeneric());
    }

    [Fact]
    public void ImplicitSpanConversions_Work()
    {
        Assert.Equal(6, ImplicitSpanConversions.Example1_ArrayToReadOnlySpan());
        Assert.Equal(9, ImplicitSpanConversions.Example2_SpanToReadOnlySpan());
        Assert.Equal(6, ImplicitSpanConversions.Example3_StringToReadOnlySpan());
        Assert.Equal(9, ImplicitSpanConversions.Example4_ExtensionReceiver());
    }

    [Fact]
    public void LambdaParameterModifiers_Work()
    {
        Assert.True(LambdaParameterModifiers.Example1_OutParameter());
        Assert.Equal(11, LambdaParameterModifiers.Example2_RefParameter());
        Assert.Equal(3, LambdaParameterModifiers.Example3_InParameter());
        Assert.True(LambdaParameterModifiers.Example4_RefReadonly());
    }

    [Fact]
    public void PartialMembers_Work()
    {
        Assert.Equal("alpha", PartialMembers.Example1_PartialConstructor());
        Assert.Equal("gamma", PartialMembers.Example2_PartialEvent());
        Assert.Equal(0, PartialMembers.Example3_Unsubscribe());
        Assert.Equal("zeta:3", PartialMembers.Example4_ConstructorInitializerLivesInImplementation());
    }

    [Fact]
    public void UserDefinedCompoundAssignment_Work()
    {
        Assert.Equal(10, UserDefinedCompoundAssignment.Example1_PlusEquals());
        Assert.Equal(7, UserDefinedCompoundAssignment.Example2_MinusEquals());
        Assert.Equal(3, UserDefinedCompoundAssignment.Example3_Increment());
        Assert.Equal(4, UserDefinedCompoundAssignment.Example4_Decrement());
        Assert.Equal(10, UserDefinedCompoundAssignment.Before_BinaryPlusAllocates());
    }
}

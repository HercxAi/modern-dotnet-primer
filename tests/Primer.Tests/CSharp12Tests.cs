using Primer.Samples.CSharp12;

namespace Primer.Tests;

public class CSharp12Tests
{
    [Fact]
    public void PrimaryConstructors_Work()
    {
        Assert.Equal("Hello, Ada!", PrimaryConstructors.Example1_ServiceInjection());
        Assert.Equal(7, PrimaryConstructors.Example2_StructDistance());
        Assert.Equal("count=12; startedAt=10", PrimaryConstructors.Example3_CaptureAndMutate());
        Assert.Equal("linus (ops)", PrimaryConstructors.Example4_DerivedType());
        Assert.Equal("Hello, Ada!", PrimaryConstructors.Before_ClassicConstructor());
    }

    [Fact]
    public void CollectionExpressions_Work()
    {
        Assert.Equal([1, 2, 3, 4], CollectionExpressions.Example1_ArrayLiteral());
        Assert.Equal(["red", "green", "blue"], CollectionExpressions.Example2_ListLiteral());
        Assert.Equal([1, 2, 0, 3, 4], CollectionExpressions.Example3_Spread());
        Assert.Equal(5, CollectionExpressions.Example4_SpanFromLiteral().Length);
        Assert.Equal(3, CollectionExpressions.Example5_EmptyAndTargetTyping());
    }

    [Fact]
    public void InlineArrays_Work()
    {
        Assert.Equal(54, InlineArrays.Example1_IndexerAndLength());
        Assert.Equal(10, InlineArrays.Example2_Foreach());
        Assert.Equal(7, InlineArrays.Example3_AsSpan());
        Assert.Equal(8, InlineArrays.Example4_SliceCopy());
    }

    [Fact]
    public void DefaultLambdaParameters_Work()
    {
        Assert.Equal(11, DefaultLambdaParameters.Example1_DefaultIncrement());
        Assert.Equal(15, DefaultLambdaParameters.Example2_OverrideDefault());
        Assert.Equal("Ada|ADA", DefaultLambdaParameters.Example3_OptionalFormatter());
        Assert.Equal(12, DefaultLambdaParameters.Example4_PassedAsDelegate());
    }

    [Fact]
    public void RefReadonlyParameters_Work()
    {
        Assert.Equal(100, RefReadonlyParameters.Example1_PassVariable());
        Assert.Equal(10, RefReadonlyParameters.Example2_InArgumentStillWorks());
        Assert.Equal(20, RefReadonlyParameters.Example3_TemporaryFromExpression());
        Assert.True(RefReadonlyParameters.Example4_DoesNotMutateCaller());
    }

    [Fact]
    public void AliasAnyType_Work()
    {
        Assert.Equal(7, AliasAnyType.Example1_TupleAlias());
        Assert.Equal(72, AliasAnyType.Example2_ArrayAlias());
        Assert.Equal(3, AliasAnyType.Example3_DictionaryAlias());
        Assert.Equal("3,4", AliasAnyType.Example4_AliasInSignature());
    }

    [Fact]
    public void ExperimentalAttribute_Work()
    {
        Assert.Equal("27", ExperimentalAttributeSamples.Example1_CallExperimentalApi());
        Assert.True(ExperimentalAttributeSamples.Example2_AttributeIsDiscoverable());
        Assert.Equal("16", ExperimentalAttributeSamples.Example3_StableApiNeedsNoSuppression());
        Assert.Equal("experimental cube helper", ExperimentalAttributeSamples.Example4_UrlIsOptionalMetadata());
    }
}

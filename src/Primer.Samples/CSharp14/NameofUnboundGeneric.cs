namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 <c>nameof</c> supports unbound generic types.
/// Why it matters: diagnostics and serializers can ask for <c>nameof(List&lt;&gt;)</c>
/// without inventing a dummy type argument.
/// </summary>
public static class NameofUnboundGeneric
{
    public static string Example1_List() => nameof(List<>);

    public static string Example2_Dictionary() => nameof(Dictionary<,>);

    public static string Example3_ClosedStillWorks() => nameof(List<int>);

    public static string Example4_CustomGeneric() => nameof(Box<>);

    public static string Before_RequiredTypeArgument() => nameof(List<int>);
}

public sealed class Box<T>
{
    public T? Value { get; init; }
}

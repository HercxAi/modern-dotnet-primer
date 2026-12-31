using System.Runtime.CompilerServices;

namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 <see cref="OverloadResolutionPriorityAttribute"/>.
/// Why it matters: library authors can add a better overload and have
/// recompiled callers pick it without breaking source compatibility.
/// </summary>
public static class OverloadResolutionPrioritySamples
{
    public static string Example1_PrefersSpanOverload() => OverloadTarget.Join("A", "B");

    public static string Example2_StillAcceptsArray() => OverloadTarget.Join("A", "B", "C");

    public static int Example3_NumericPriority() => OverloadTarget.ParseNumber("21");

    public static string Example4_ExplicitLowerPriorityCall() =>
        OverloadTarget.JoinLegacy(["x", "y"]);
}

public static class OverloadTarget
{
    [OverloadResolutionPriority(1)]
    public static string Join(params ReadOnlySpan<string> values) => string.Join("-", values.ToArray());

    [OverloadResolutionPriority(0)]
    public static string JoinLegacy(string[] values) => string.Join("-", values);

    [OverloadResolutionPriority(1)]
    public static int ParseNumber(ReadOnlySpan<char> text) => int.Parse(text);

    public static int ParseNumber(string text) => int.Parse(text);
}

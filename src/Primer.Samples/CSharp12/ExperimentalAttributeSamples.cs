using System.Diagnostics.CodeAnalysis;

namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 <see cref="ExperimentalAttribute"/>.
/// Why it matters: library authors can ship preview APIs that compile,
/// while callers must opt in with a diagnostic ID instead of discovering risk at runtime.
/// </summary>
public static class ExperimentalAttributeSamples
{
    public static string Example1_CallExperimentalApi()
    {
#pragma warning disable PRIMER001
        return ExperimentalMath.Cube(3).ToString();
#pragma warning restore PRIMER001
    }

    public static bool Example2_AttributeIsDiscoverable()
    {
#pragma warning disable PRIMER001
        var attribute = typeof(ExperimentalMath)
            .GetCustomAttributes(typeof(ExperimentalAttribute), inherit: false)
            .Cast<ExperimentalAttribute>()
            .Single();
        return attribute.DiagnosticId == "PRIMER001";
#pragma warning restore PRIMER001
    }

    public static string Example3_StableApiNeedsNoSuppression() => StableMath.Square(4).ToString();

    public static string Example4_UrlIsOptionalMetadata()
    {
#pragma warning disable PRIMER001
        return ExperimentalMath.Describe();
#pragma warning restore PRIMER001
    }
}

[Experimental("PRIMER001", UrlFormat = "https://github.com/HercxAi/modern-dotnet-primer")]
public static class ExperimentalMath
{
    public static int Cube(int value) => value * value * value;

    public static string Describe() => "experimental cube helper";
}

public static class StableMath
{
    public static int Square(int value) => value * value;
}

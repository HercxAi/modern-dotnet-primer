namespace Primer.Samples.CSharp15;

/// <summary>
/// C# 15 non-virtual static interface members.
/// Why it matters: an interface can expose a static helper without requiring
/// every implementer to redeclare it, even on runtimes without default interface methods.
/// </summary>
public static class StaticInterfaceMembers
{
    public static double Example1_ToMeters() => IMeasurement.ToMeters(250);

    public static string Example2_ParseId() => IIdentity.Normalize("  AbC ");

    public static int Example3_DefaultCapacity() => IBufferPolicy.DefaultCapacity;

    public static bool Example4_ImplementerStillWorks()
    {
        IMeasurement measurement = new CentimeterMeasurement(150);
        return measurement.Centimeters == 150 && IMeasurement.ToMeters(measurement.Centimeters) == 1.5;
    }
}

public interface IMeasurement
{
    double Centimeters { get; }

    static double ToMeters(double centimeters) => centimeters / 100;
}

public interface IIdentity
{
    static string Normalize(string value) => value.Trim().ToUpperInvariant();
}

public interface IBufferPolicy
{
    static int DefaultCapacity => 256;
}

public sealed class CentimeterMeasurement(double centimeters) : IMeasurement
{
    public double Centimeters { get; } = centimeters;
}

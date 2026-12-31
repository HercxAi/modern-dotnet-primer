namespace Primer.Samples.CSharp15;

/// <summary>
/// C# 15 closed hierarchies.
/// Why it matters: a <c>closed</c> base type tells the compiler every direct
/// descendant lives in this assembly, so switches can be exhaustive without a default arm.
/// </summary>
public static class ClosedHierarchies
{
    public static string Example1_GateState() => Describe(new Open(50));

    public static string Example2_ClosedGate() => Describe(new Closed());

    public static string Example3_ShapeAreaLabel() => AreaLabel(new ClosedCircle(2));

    public static bool Example4_IsClosedTypeAbstract() => typeof(GateState).IsAbstract;

    public static string Describe(GateState state) => state switch
    {
        Closed => "closed",
        Open(var percent) => $"{percent}% open",
    };

    public static string AreaLabel(ClosedShape shape) => shape switch
    {
        ClosedCircle circle => $"circle:{circle.Radius}",
        ClosedSquare square => $"square:{square.Side}",
    };
}

public closed record class GateState;
public record class Closed : GateState;
public record class Open(float Percent) : GateState;

public closed record class ClosedShape;
public record class ClosedCircle(double Radius) : ClosedShape;
public record class ClosedSquare(double Side) : ClosedShape;

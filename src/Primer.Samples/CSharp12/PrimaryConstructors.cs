namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 primary constructors on classes and structs.
/// Why it matters: constructor parameters become available throughout the type body,
/// which removes the usual field-assignment boilerplate for services and small models.
/// </summary>
public static class PrimaryConstructors
{
    public static string Example1_ServiceInjection()
    {
        var greeter = new Greeter("Ada");
        return greeter.Greet();
    }

    public static int Example2_StructDistance()
    {
        var origin = new Point(0, 0);
        var point = new Point(3, 4);
        return origin.Manhattan(point);
    }

    public static string Example3_CaptureAndMutate()
    {
        var counter = new Counter(10);
        counter.Increment();
        counter.Increment();
        return counter.Describe();
    }

    public static string Example4_DerivedType()
    {
        var admin = new AdminUser("linus", "ops");
        return admin.Describe();
    }

    public static string Before_ClassicConstructor()
    {
        var greeter = new ClassicGreeter("Ada");
        return greeter.Greet();
    }
}

public sealed class Greeter(string name)
{
    public string Greet() => $"Hello, {name}!";
}

public readonly struct Point(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public int Manhattan(Point other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
}

public sealed class Counter(int start)
{
    private readonly int _start = start;
    private int _value = start;

    public void Increment() => _value++;

    public string Describe() => $"count={_value}; startedAt={_start}";
}

public class User(string name)
{
    public string Name { get; } = name;
}

public sealed class AdminUser(string name, string role) : User(name)
{
    public string Describe() => $"{Name} ({role})";
}

file sealed class ClassicGreeter
{
    private readonly string _name;

    public ClassicGreeter(string name) => _name = name;

    public string Greet() => $"Hello, {_name}!";
}

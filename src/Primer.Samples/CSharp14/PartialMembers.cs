namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 partial constructors and partial events.
/// Why it matters: generators can declare construction and event contracts
/// while the implementation stays in handwritten code.
/// </summary>
public static class PartialMembers
{
    public static string Example1_PartialConstructor()
    {
        var widget = new Widget("alpha");
        return widget.Name;
    }

    public static string Example2_PartialEvent()
    {
        var widget = new Widget("beta");
        string? observed = null;
        widget.Changed += value => observed = value;
        widget.Rename("gamma");
        return observed ?? "none";
    }

    public static int Example3_Unsubscribe()
    {
        var widget = new Widget("delta");
        var hits = 0;
        void Handler(string _) => hits++;
        widget.Changed += Handler;
        widget.Changed -= Handler;
        widget.Rename("epsilon");
        return hits;
    }

    public static string Example4_ConstructorInitializerLivesInImplementation()
    {
        var widget = new Widget("zeta", 3);
        return $"{widget.Name}:{widget.Version}";
    }
}

public partial class Widget
{
    public partial Widget(string name);

    public partial event Action<string>? Changed;
}

public partial class Widget
{
    private Action<string>? _changed;

    public string Name { get; private set; }

    public int Version { get; }

    public partial Widget(string name)
        : this(name, 1)
    {
    }

    public Widget(string name, int version)
    {
        Name = name;
        Version = version;
    }

    public partial event Action<string>? Changed
    {
        add => _changed += value;
        remove => _changed -= value;
    }

    public void Rename(string name)
    {
        Name = name;
        _changed?.Invoke(name);
    }
}

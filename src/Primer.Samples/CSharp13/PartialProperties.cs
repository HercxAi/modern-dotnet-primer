namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 partial properties and indexers.
/// Why it matters: source generators can declare a property contract
/// while handwritten code supplies the implementation.
/// </summary>
public static class PartialProperties
{
    public static string Example1_PartialProperty()
    {
        var person = new GeneratedPerson { Name = "Grace" };
        return person.Name;
    }

    public static int Example2_PartialIndexer()
    {
        var map = new GeneratedMap();
        map[2] = 20;
        return map[2];
    }

    public static string Example3_GeneratorStyleValidation()
    {
        var person = new GeneratedPerson { Name = "  alan  " };
        return person.Name;
    }

    public static bool Example4_PartialIndexerMissingKey()
    {
        var map = new GeneratedMap();
        return map[0] == 0;
    }
}

public partial class GeneratedPerson
{
    public partial string Name { get; set; }
}

public partial class GeneratedPerson
{
    private string _name = string.Empty;

    public partial string Name
    {
        get => _name;
        set => _name = value.Trim();
    }
}

public partial class GeneratedMap
{
    public partial int this[int index] { get; set; }
}

public partial class GeneratedMap
{
    private readonly Dictionary<int, int> _values = [];

    public partial int this[int index]
    {
        get => _values.GetValueOrDefault(index);
        set => _values[index] = value;
    }
}

namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 null-conditional assignment.
/// Why it matters: <c>customer?.Order = value</c> evaluates the right-hand side
/// only when the receiver is non-null, which removes a common if-not-null block.
/// </summary>
public static class NullConditionalAssignment
{
    public static string Example1_AssignWhenPresent()
    {
        Customer? customer = new() { Name = "Ada" };
        customer?.Order = "keyboard";
        return customer!.Order!;
    }

    public static bool Example2_SkipWhenNull()
    {
        Customer? customer = null;
        var evaluated = false;
        customer?.Order = Flag(ref evaluated);
        return evaluated;
    }

    private static string Flag(ref bool evaluated)
    {
        evaluated = true;
        return "x";
    }

    public static int Example3_CompoundAssignment()
    {
        CounterBox? box = new() { Count = 2 };
        box?.Count += 3;
        return box!.Count;
    }

    public static int Example4_NullConditionalIndexer()
    {
        int[]? values = [1, 2, 3];
        values?[1] = 9;
        return values![1];
    }

    public static string Before_ExplicitNullCheck(Customer? customer, string order)
    {
        if (customer is not null)
        {
            customer.Order = order;
        }

        return customer?.Order ?? "none";
    }
}

public sealed class Customer
{
    public string Name { get; set; } = string.Empty;
    public string? Order { get; set; }
}

public sealed class CounterBox
{
    public int Count { get; set; }
}

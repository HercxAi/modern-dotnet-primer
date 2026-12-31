namespace Primer.Samples.CSharp15;

/// <summary>
/// C# 15 union types.
/// Why it matters: a return value can be one of a declared set of cases,
/// and the compiler checks that a switch handles every case.
/// </summary>
public static class UnionTypes
{
    public static string Example1_PetName()
    {
        Pet pet = new Dog("Rex");
        return pet switch
        {
            Dog d => d.Name,
            Cat c => c.Name,
            Bird b => b.Name,
        };
    }

    public static string Example2_ProductLookup()
    {
        ProductLookup found = new Product(42, "Keyboard");
        ProductLookup missing = new ProductNotFound(7);
        return $"{Describe(found)}|{Describe(missing)}";
    }

    public static string Example3_ImplicitConversion()
    {
        Pet pet = new Cat("Misty");
        return pet.Value?.GetType().Name ?? "none";
    }

    public static int Example4_ReadingUnion()
    {
        Reading reading = 42;
        return reading switch
        {
            int n => n,
            string s => s.Length,
        };
    }

    private static string Describe(ProductLookup result) => result switch
    {
        Product product => product.Name,
        ProductNotFound missing => $"missing:{missing.Id}",
    };
}

public record class Cat(string Name);
public record class Dog(string Name);
public record class Bird(string Name);
public union Pet(Cat, Dog, Bird);

public sealed record Product(int Id, string Name);
public sealed record ProductNotFound(int Id);
public union ProductLookup(Product, ProductNotFound);

public union Reading(int, string);

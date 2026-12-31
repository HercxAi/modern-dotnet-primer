namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 extension members: instance properties, static members, and operators.
/// Why it matters: extensions can now look like real members of the receiver type,
/// including properties such as <c>sequence.IsEmpty</c>.
/// </summary>
public static class ExtensionMembers
{
    public static bool Example1_InstanceProperty()
    {
        IEnumerable<int> empty = [];
        return empty.IsEmpty;
    }

    public static int Example2_InstanceMethodStillWorks()
    {
        IEnumerable<int> values = [1, 2, 3, 4];
        return values.CountGreaterThan(2);
    }

    public static IEnumerable<int> Example3_StaticExtensionMethod() =>
        IEnumerable<int>.Combine([1, 2], [3]);

    public static bool Example4_StaticExtensionProperty() =>
        IEnumerable<int>.Identity.IsEmpty;

    public static int[] Example5_StaticOperator()
    {
        IEnumerable<int> left = [1, 2];
        IEnumerable<int> right = [3];
        return [.. left + right];
    }
}

public static class EnumerableExtensions
{
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !source.Any();

        public int CountGreaterThan(TSource threshold) =>
            source.Count(item => Comparer<TSource>.Default.Compare(item, threshold) > 0);
    }

    extension<TSource>(IEnumerable<TSource>)
    {
        public static IEnumerable<TSource> Combine(IEnumerable<TSource> first, IEnumerable<TSource> second) =>
            first.Concat(second);

        public static IEnumerable<TSource> Identity => [];

        public static IEnumerable<TSource> operator +(IEnumerable<TSource> left, IEnumerable<TSource> right) =>
            left.Concat(right);
    }
}

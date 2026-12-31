using Point2D = (int X, int Y);
using IntPair = int[];
using StringMap = System.Collections.Generic.Dictionary<string, int>;

namespace Primer.Samples.CSharp12;

/// <summary>
/// C# 12 aliases for any type, including tuples, arrays, and constructed generics.
/// Why it matters: domain names can replace noisy tuple or collection spellings
/// at the file level without introducing a wrapper type.
/// </summary>
public static class AliasAnyType
{
    public static int Example1_TupleAlias()
    {
        Point2D point = (3, 4);
        return point.X + point.Y;
    }

    public static int Example2_ArrayAlias()
    {
        IntPair pair = [8, 9];
        return pair[0] * pair[1];
    }

    public static int Example3_DictionaryAlias()
    {
        StringMap map = new() { ["alpha"] = 1, ["beta"] = 2 };
        return map["alpha"] + map["beta"];
    }

    public static string Example4_AliasInSignature()
    {
        return Format((3, 4));
    }

    private static string Format(Point2D point) => $"{point.X},{point.Y}";
}

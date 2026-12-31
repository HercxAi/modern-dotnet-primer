namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 modifiers on simple lambda parameters.
/// Why it matters: <c>out</c>, <c>ref</c>, and <c>in</c> lambdas no longer need
/// explicit parameter types when the delegate already supplies them.
/// </summary>
public static class LambdaParameterModifiers
{
    public static bool Example1_OutParameter()
    {
        TryParse<int> parse = (text, out result) => int.TryParse(text, out result);
        return parse("42", out var value) && value == 42;
    }

    public static int Example2_RefParameter()
    {
        RefIncrement increment = (ref value) => value++;
        var number = 10;
        increment(ref number);
        return number;
    }

    public static int Example3_InParameter()
    {
        InReader reader = (in value) => value.Length;
        var text = "abc";
        return reader(in text);
    }

    public static bool Example4_RefReadonly()
    {
        RefReadonlyCheck check = (ref readonly value) => value > 0;
        var number = 3;
        return check(in number);
    }

    private delegate bool TryParse<T>(string text, out T result);

    private delegate void RefIncrement(ref int value);

    private delegate int InReader(in string value);

    private delegate bool RefReadonlyCheck(ref readonly int value);
}

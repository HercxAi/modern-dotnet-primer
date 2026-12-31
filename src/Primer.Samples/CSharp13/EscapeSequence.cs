namespace Primer.Samples.CSharp13;

/// <summary>
/// C# 13 <c>\e</c> escape for U+001B.
/// Why it matters: ANSI terminal sequences can be written without the ambiguous
/// <c>\x1b</c> form, which used to swallow following hex digits.
/// </summary>
public static class EscapeSequence
{
    public static char Example1_EscapeChar() => '\e';

    public static string Example2_AnsiReset() => "\e[0m";

    public static string Example3_BoldText() => "\e[1mOK\e[0m";

    public static bool Example4_MatchesUnicodeEscape() => '\e' == '\u001b';

    public static string Before_HexEscape() => "\u001b[0m";
}

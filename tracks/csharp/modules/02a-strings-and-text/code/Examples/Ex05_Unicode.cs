// Example: Unicode — char vs Rune vs grapheme, surrogates, normalization.
// Module: csharp/02a-strings-and-text (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Unicode"
using System.Globalization;
using System.Text;

namespace Examples;

public static class UnicodeText
{
    #region lengths
    public static (int Chars, int Runes, int Graphemes, int Utf8Bytes) Lengths(string s) => (
        s.Length,                                // UTF-16 code units
        s.EnumerateRunes().Count(),              // Unicode scalar values
        new StringInfo(s).LengthInTextElements,  // what a user sees as characters
        Encoding.UTF8.GetByteCount(s));
    #endregion

    #region naive-reverse
    public static string ReverseNaive(string s)
    {
        char[] a = s.ToCharArray();
        Array.Reverse(a); // swaps the two halves of every surrogate pair
        return new string(a);
    }
    #endregion

    #region runes
    public static string[] Describe(string s) =>
        s.EnumerateRunes()
         .Select(r => $"U+{r.Value:X4} {Rune.GetUnicodeCategory(r)} utf16={r.Utf16SequenceLength} utf8={r.Utf8SequenceLength}")
         .ToArray();
    #endregion

    #region normalize
    public static bool[] Normalization()
    {
        string composed = "\u00E9";     // é as one code point
        string decomposed = "e\u0301";  // e + combining acute accent
        return [
            composed == decomposed,                                          // ordinal: different
            composed.Normalize() == decomposed.Normalize(),                  // NFC by default
            string.Equals(composed, decomposed, StringComparison.InvariantCulture)];
    }
    #endregion

    #region char-categories
    public static (bool Letter, bool Digit, bool AsciiDigit) Categories(char c) =>
        (char.IsLetter(c), char.IsDigit(c), char.IsAsciiDigit(c));
    #endregion
}

// Example: encodings — byte counts, BOM, invalid bytes, Base64, hex, ASCII helpers.
// Module: csharp/02a-strings-and-text (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Encoding"
using System.Buffers.Text;
using System.Text;

namespace Examples;

public static class Encodings
{
    #region encodings
    public static (int Utf8, int Utf16, int Latin1, string Ascii) Encode(string s) => (
        Encoding.UTF8.GetByteCount(s),
        Encoding.Unicode.GetByteCount(s),                    // UTF-16 LE
        Encoding.Latin1.GetByteCount(s),
        Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(s))); // non-ASCII becomes ?
    #endregion

    #region bom
    public static (int Default, int Utf8Property, int NoBom) Bom(string path)
    {
        File.WriteAllText(path, "hi");                      // UTF-8 without BOM
        int a = File.ReadAllBytes(path).Length;
        File.WriteAllText(path, "hi", Encoding.UTF8);       // Encoding.UTF8 emits a BOM
        int b = File.ReadAllBytes(path).Length;
        File.WriteAllText(path, "hi", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        int c = File.ReadAllBytes(path).Length;
        return (a, b, c);
    }
    #endregion

    #region invalid-bytes
    public static (string Lenient, string Strict) Decode(byte[] bytes)
    {
        string lenient = Encoding.UTF8.GetString(bytes); // bad bytes become U+FFFD
        try
        {
            var strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
            return (lenient, strict.GetString(bytes));
        }
        catch (DecoderFallbackException e)
        {
            return (lenient, e.GetType().Name);
        }
    }
    #endregion

    #region binary-text
    public static string[] BinaryAsText(byte[] data) => [
        Convert.ToBase64String(data),
        Base64Url.EncodeToString(data),   // URL-safe: - and _, no padding
        Convert.ToHexString(data),
        Convert.ToHexStringLower(data)];
    #endregion

    #region ascii
    public static (bool IsAscii, string Lower, bool EqualsIgnoreCase) AsciiHelpers(string s)
    {
        Span<char> lower = stackalloc char[s.Length];
        Ascii.ToLower(s, lower, out int written);
        return (Ascii.IsValid(s), new string(lower[..written]), Ascii.EqualsIgnoreCase(s, "HELLO"));
    }
    #endregion
}

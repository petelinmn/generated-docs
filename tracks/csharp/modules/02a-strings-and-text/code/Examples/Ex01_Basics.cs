// Example: string basics — immutability, literal kinds, UTF-8 literals, empty checks.
// Module: csharp/02a-strings-and-text (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Basics"
namespace Examples;

public static class StringBasics
{
    #region immutability
    public static (string Original, string Upper) Immutability()
    {
        string s = "hello";
        string upper = s.ToUpperInvariant(); // a new string; s is unchanged
        return (s, upper);
    }
    #endregion

    #region literals
    public static string[] Literals()
    {
        string path = @"C:\temp\new";             // verbatim: \ is not an escape
        string json = """
            {"name": "Ann", "tags": ["a", "b"]}
            """;                                  // raw: no escaping, indentation trimmed
        int id = 7;
        string interp = $$"""{"id": {{id}}}""";    // $$: holes are {{ }}, single { is text
        return [path, json, interp];
    }
    #endregion

    #region utf8-literal
    public static int Utf8Literal()
    {
        ReadOnlySpan<byte> bytes = "Привет"u8; // UTF-8 bytes baked into the assembly
        return bytes.Length;                     // 12: a Cyrillic letter is 2 bytes
    }
    #endregion

    #region empty-checks
    public static bool[] EmptyChecks(string? s) =>
        [string.IsNullOrEmpty(s), string.IsNullOrWhiteSpace(s)];
    #endregion
}

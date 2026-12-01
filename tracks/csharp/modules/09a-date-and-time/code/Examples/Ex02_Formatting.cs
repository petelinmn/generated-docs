// Example: machine-readable text is round-trip format plus invariant culture.
// Module: csharp/09a-date-and-time (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Format"
using System.Globalization;

namespace Examples;

#region format
public static class Iso
{
    public static string Write(DateTimeOffset value) => value.ToString("O", CultureInfo.InvariantCulture);

    // ParseExact rejects anything that is not exactly the agreed format.
    public static bool TryRead(string text, out DateTimeOffset value) =>
        DateTimeOffset.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
}
#endregion

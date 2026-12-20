// Example: escaping text for URLs, HTML and JavaScript.
// Module: csharp/02a-strings-and-text (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Escaping"
using System.Net;
using System.Text.Encodings.Web;

namespace Examples;

public static class Escaping
{
    #region escaping
    public static string[] Escape(string s) => [
        Uri.EscapeDataString(s),               // one URL component: space -> %20
        WebUtility.UrlEncode(s),               // form encoding: space -> +
        WebUtility.HtmlEncode(s),
        HtmlEncoder.Default.Encode(s),         // stricter: encodes non-ASCII too
        JavaScriptEncoder.Default.Encode(s)];
    #endregion
}

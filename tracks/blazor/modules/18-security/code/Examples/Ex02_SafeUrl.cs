// Example: only web addresses may become a link.
// Module: blazor/18-security (advanced)
namespace Examples;

public static class Ex02_SafeUrl
{
    // An allow list: everything that is not http(s) is rejected, including javascript: and data:.
    public static string? ForLink(string? input) =>
        Uri.TryCreate(input, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri.AbsoluteUri
            : null;
}

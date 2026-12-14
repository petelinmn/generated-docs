// Example: accept only a local address to return to after signing in.
// Module: blazor/recipes/identity-auth (advanced)
namespace Examples;

public static class Ex04_ReturnUrl
{
    public static string Safe(string? url) =>
        url is ['/', ..] and not ['/', '/' or '\\', ..] ? url : "/";
}

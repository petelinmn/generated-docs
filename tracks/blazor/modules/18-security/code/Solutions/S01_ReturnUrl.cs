// Solution: exercise 1 - a return address that stays inside the application.
// Module: blazor/18-security (exercises)
namespace Solutions;

public static class S01_ReturnUrl
{
    public static string Local(string? returnUrl)
    {
        // A local path starts with exactly one slash: "//host" and "/\host" lead elsewhere.
        var local = returnUrl is ['/', ..]
                    && !(returnUrl is [_, '/' or '\\', ..])
                    && !returnUrl.Any(char.IsControl);
        return local ? returnUrl! : "/";
    }
}

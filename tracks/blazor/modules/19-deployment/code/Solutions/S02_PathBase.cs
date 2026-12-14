// Solution: exercise 2 - normalize a configured sub-path.
// Module: blazor/19-deployment (exercises)
namespace Solutions;

public static class S02_PathBase
{
    public static string Normalize(string? value)
    {
        var trimmed = value?.Trim().Trim('/');
        return string.IsNullOrEmpty(trimmed) ? "" : "/" + trimmed;
    }
}

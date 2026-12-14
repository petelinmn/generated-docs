// Solution: exercise 3 - which render modes a prerendered page asks for.
// Module: blazor/01-first-app (exercises)
// Tests:  dotnet test --filter-class "*SolutionsTests"
using System.Text.RegularExpressions;

namespace Solutions;

public static partial class S03_Markers
{
    // Every interactive root component is wrapped in an HTML comment such as
    // <!--Blazor:{"type":"server",...}-->; static pages have none.
    [GeneratedRegex("""<!--Blazor:\{"type":"(?<type>\w+)""")]
    private static partial Regex Marker();

    public static string[] RenderModes(string html) =>
        [.. Marker().Matches(html).Select(m => m.Groups["type"].Value).Distinct()];
}

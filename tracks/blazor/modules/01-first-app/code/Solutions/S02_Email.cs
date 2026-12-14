// Solution: exercise 2 - build an e-mail body from a component with HtmlRenderer.
// Module: blazor/01-first-app (exercises)
// Tests:  dotnet test --filter-class "*SolutionsTests"
namespace Solutions;

public static class S02_Email
{
    public static Task<string> WelcomeAsync(string name) =>
        Examples.Ex02_HtmlRendering.RenderAsync<S02_WelcomeEmail>(
            new Dictionary<string, object?> { [nameof(S02_WelcomeEmail.Name)] = name });
}

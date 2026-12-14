// Solution: exercise 2 - an items provider over a paged API.
// Module: blazor/15-rendering-performance (exercises)
using Microsoft.AspNetCore.Components.Web.Virtualization;

namespace Solutions;

public static class S02_Pages
{
    public delegate Task<(IReadOnlyList<T> Items, int Total)> PageLoader<T>(
        int skip, int take, CancellationToken cancellationToken);

    public static ItemsProviderDelegate<T> From<T>(PageLoader<T> load) => async request =>
    {
        var (items, total) = await load(request.StartIndex, request.Count, request.CancellationToken);
        return new ItemsProviderResult<T>(items, total);
    };
}

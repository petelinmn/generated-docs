// Solution: exercise 1 - keyset (seek) paging instead of Skip.
// Module: blazor/recipes/data-grid-virtualization (exercises)
using Examples;

namespace Solutions;

public static class S01_Keyset
{
    // The next page starts after the last seen (Price, Id) pair; nothing is skipped by counting.
    public static IQueryable<Product> After(
        IQueryable<Product> products, decimal price, int id, int take) =>
        products
            .Where(p => p.Price > price || (p.Price == price && p.Id > id))
            .OrderBy(p => p.Price).ThenBy(p => p.Id)
            .Take(take);
}

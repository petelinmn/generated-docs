// Example: the data source: only the requested window ever leaves it.
// Module: blazor/recipes/data-grid-virtualization (basics)
namespace Examples;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record ProductQuery(int Skip, int Take, string Search = "", string Sort = "Id", bool Descending = false);

public sealed record ProductPage(IReadOnlyList<Product> Items, int Total);

public sealed class ProductStore
{
    private readonly IReadOnlyList<Product> data =
        [.. Enumerable.Range(1, 100_000).Select(i => new Product(i, $"Product {i:000000}", i * 7 % 1000))];

    // Kept so that examples and tests can see what was really asked for.
    public List<ProductQuery> Log { get; } = [];

    public async Task<ProductPage> GetAsync(ProductQuery query, CancellationToken cancellationToken = default)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        Log.Add(query);

        var found = query.Search.Length == 0
            ? data
            : [.. data.Where(p => p.Name.Contains(query.Search, StringComparison.OrdinalIgnoreCase))];

        IEnumerable<Product> sorted = (query.Sort, query.Descending) switch
        {
            ("Name", false) => found.OrderBy(p => p.Name),
            ("Name", true) => found.OrderByDescending(p => p.Name),
            ("Price", false) => found.OrderBy(p => p.Price).ThenBy(p => p.Id),
            ("Price", true) => found.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            (_, true) => found.OrderByDescending(p => p.Id),
            _ => found
        };

        return new ProductPage([.. sorted.Skip(query.Skip).Take(query.Take)], found.Count);
    }
}

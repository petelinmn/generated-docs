using System.Collections.Concurrent;

namespace Review.Catalog.Fixed;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record NewProduct(string? Name, decimal Price);

public static class CatalogApi
{
    public static IEndpointRouteBuilder MapCatalog(this IEndpointRouteBuilder app)
    {
        var products = new ConcurrentDictionary<int, Product>();
        var lastId = 0;

        app.MapGet("/products/{id:int}", (int id) =>
            products.TryGetValue(id, out var product) ? Results.Ok(product) : Results.NotFound());

        app.MapGet("/products", (decimal? maxPrice) =>
            products.Values
                .Where(p => maxPrice is null || p.Price <= maxPrice)
                .OrderBy(p => p.Id));

        app.MapPost("/products", (NewProduct input) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 50)
            {
                errors["name"] = ["The name must be 1 to 50 characters."];
            }
            if (input.Price <= 0)
            {
                errors["price"] = ["The price must be greater than zero."];
            }
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var product = new Product(Interlocked.Increment(ref lastId), input.Name!.Trim(), input.Price);
            products[product.Id] = product;
            return Results.Created($"/products/{product.Id}", product);
        });

        return app;
    }
}

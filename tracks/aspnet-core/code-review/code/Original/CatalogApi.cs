namespace Review.Catalog;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record NewProduct(string Name, decimal Price);

public static class CatalogApi
{
    public static IEndpointRouteBuilder MapCatalog(this IEndpointRouteBuilder app)
    {
        var products = new List<Product>();

        app.MapGet("/products/{id:int}", (int id) =>
            Results.Ok(products.FirstOrDefault(p => p.Id == id)));

        app.MapGet("/products", (decimal? maxPrice) =>
            products.Where(p => p.Price <= maxPrice));

        app.MapPost("/products", (NewProduct input) =>
        {
            var product = new Product(products.Count + 1, input.Name, input.Price);
            products.Add(product);
            return Results.Ok(product);
        });

        return app;
    }
}

---
title: "01 · A product catalog API"
lang: en
track: aspnet-core
kind: code-review
doc: task
slug: 01-catalog-api
part: 1
tags: [code-review]
versions: ".NET 11, xUnit v3"
status: draft
updated: 2026-12-16
---


# 01 · A product catalog API 🟢

🌐 [Русский](01-catalog-api.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A minimal API for a catalog. Requirements:

- `GET /products/{id}`: the product or `404`.
- `GET /products?maxPrice=10`: products not more expensive than `maxPrice`; without the parameter, all products.
- `POST /products` with `{ "name": "...", "price": 1.5 }`: the name is non-empty and at most 50 characters, the price is above zero. Success is `201` with a `Location` header and the created product. A failure is `400` describing the errors per field.

## Code

`CatalogApi.cs`:

```csharp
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 14 · important · a missing product is answered with `200`**

`FirstOrDefault` returns `null` and `Results.Ok(null)` is a `200` with an empty body. The client cannot tell "does not exist" from "exists". Check the result and return `Results.NotFound()`.

**PR comment:** "A missing product needs `404`"

</details>

<details><summary>Problem 2</summary>

**Line 17 · blocker · a comparison with `null` gives an empty list**

For `decimal?` the `<=` operator with `null` returns `false`: without `maxPrice` not a single product passes. The filter must be optional: `maxPrice is null || p.Price <= maxPrice`.

**PR comment:** "Blocker: without `maxPrice` the catalog is empty"

</details>

<details><summary>Problem 3</summary>

**Line 21 · important · the input is not validated**

An empty or too long name, `null` (the field is absent from the JSON) and a negative price go into the catalog. Validate and answer `400` with `Results.ValidationProblem`.

**PR comment:** "Validate the input and answer `400`"

</details>

<details><summary>Problem 4</summary>

**Line 23 · important · creation answers `200` without `Location`**

A created resource needs `201 Created` and the address of the new resource: `Results.Created($"/products/{id}", product)`.

**PR comment:** "`201` and `Location`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 13.** The `:int` route constraint is right: a request for `/products/abc` does not match the route and gets `404` without any handler code.

</details>

<details><summary>Comments that do not count</summary>

A `List<Product>` is modified by concurrent requests: a real service needs a thread-safe or external repository. The `Count + 1` id is unreliable too. The fixed version solves it with a `ConcurrentDictionary` and `Interlocked`, but the real store is a database.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/CatalogApi.cs](code/Fixed/CatalogApi.cs), [code/Tests/CatalogApiTests.cs](code/Tests/CatalogApiTests.cs).

```bash
cd tracks/aspnet-core/code-review/code
dotnet test --filter "FullyQualifiedName~CatalogApiTests"
```

</details>

<details><summary>Related materials</summary>

- [Minimal APIs](../modules/04-minimal-apis/overview.en.md)
- [Binding and validation](../modules/06-binding-and-validation/overview.en.md)
- [Routing](../modules/03-routing/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Minimal APIs: responses](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses)
- [TypedResults and Results](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.results)
- [Validation in minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding#validation)

</details>

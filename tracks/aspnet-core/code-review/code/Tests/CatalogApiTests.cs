// Task 01: each problem is shown on the original code and checked on the fixed one.
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Old = Review.Catalog;
using New = Review.Catalog.Fixed;

public class CatalogApiTests
{
    private static async Task<HttpClient> Start(Action<WebApplication> map)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        var app = builder.Build();
        map(app);
        await app.StartAsync();
        return app.GetTestClient();
    }

    private static Task<HttpClient> Original() => Start(app => Old.CatalogApi.MapCatalog(app));

    private static Task<HttpClient> Fixed() => Start(app => New.CatalogApi.MapCatalog(app));

    [Fact]
    public async Task A_missing_product_is_ok_with_an_empty_body()
    {
        var response = await (await Original()).GetAsync("/products/42");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("", await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.NotFound, (await (await Fixed()).GetAsync("/products/42")).StatusCode);
    }

    [Fact]
    public async Task Without_a_filter_nothing_is_returned()
    {
        var original = await Original();
        await original.PostAsJsonAsync("/products", new { name = "tea", price = 2 });
        Assert.Empty((await original.GetFromJsonAsync<Old.Product[]>("/products"))!);

        var fixedClient = await Fixed();
        await fixedClient.PostAsJsonAsync("/products", new { name = "tea", price = 2 });
        await fixedClient.PostAsJsonAsync("/products", new { name = "cake", price = 20 });
        Assert.Equal(2, (await fixedClient.GetFromJsonAsync<New.Product[]>("/products"))!.Length);
        Assert.Single((await fixedClient.GetFromJsonAsync<New.Product[]>("/products?maxPrice=10"))!);
    }

    [Fact]
    public async Task Creation_answers_ok_without_a_location()
    {
        var response = await (await Original()).PostAsJsonAsync("/products", new { name = "tea", price = 2 });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Null(response.Headers.Location);

        response = await (await Fixed()).PostAsJsonAsync("/products", new { name = "tea", price = 2 });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("/products/1", response.Headers.Location!.OriginalString);
    }

    [Theory]
    [InlineData("""{"name":"","price":2}""")]
    [InlineData("""{"price":2}""")]
    [InlineData("""{"name":"tea","price":-1}""")]
    public async Task Invalid_products_are_accepted(string json)
    {
        var body = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        Assert.Equal(HttpStatusCode.OK, (await (await Original()).PostAsync("/products", body)).StatusCode);

        body = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await (await Fixed()).PostAsync("/products", body);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("\"errors\"", await response.Content.ReadAsStringAsync());
    }
}

// Example: a hand-written fake, async states and navigation.
// Module: blazor/14-testing-bunit (advanced)
using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class Ex02_ProductListTests : BunitContext
{
    private sealed class FakeApi : IProductApi
    {
        public TaskCompletionSource<IReadOnlyList<Product>> Response { get; } = new();
        public Task<IReadOnlyList<Product>> GetAsync(CancellationToken cancellationToken) => Response.Task;
    }

    private readonly FakeApi api = new();

    public Ex02_ProductListTests() => Services.AddSingleton<IProductApi>(api);

    [Fact]
    public void Shows_loading_and_then_data()
    {
        var cut = Render<ProductList>();
        cut.Find(".loading");

        // The test decides when the "server" answers.
        api.Response.SetResult([new Product(7, "Tea")]);

        cut.WaitForAssertion(() => Assert.Equal("Tea", cut.Find("li").TextContent));
    }

    [Fact]
    public void Shows_an_error_when_the_service_fails()
    {
        api.Response.SetException(new HttpRequestException("down"));

        var cut = Render<ProductList>();

        cut.WaitForElement(".error");
    }

    [Fact]
    public void Opens_the_product_page()
    {
        api.Response.SetResult([new Product(7, "Tea")]);
        var cut = Render<ProductList>();
        var navigation = Services.GetRequiredService<BunitNavigationManager>();

        cut.Find("li button").Click();

        Assert.EndsWith("/products/7", navigation.Uri);
    }
}

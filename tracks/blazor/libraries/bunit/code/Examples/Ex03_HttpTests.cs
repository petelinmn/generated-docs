// Example: a fake HttpMessageHandler instead of a server.
// Module: blazor/libraries/bunit (advanced)
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class Ex03_HttpTests : BunitContext
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri!.PathAndQuery);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new Rates.Rate(1.25m))
            });
        }
    }

    [Fact]
    public void Shows_the_rate_from_the_api()
    {
        var handler = new FakeHandler();
        Services.AddSingleton(new HttpClient(handler) { BaseAddress = new Uri("http://api/") });

        var cut = Render<Rates>();

        cut.WaitForAssertion(() => Assert.Equal("1.25", cut.Find("#rate").TextContent));
        Assert.Equal(["/rates/eur"], handler.Requests);
    }
}

// Task 02: each problem is shown on the original code and checked on the fixed one.
using System.Net;
using System.Text;
using Old = Shop.Billing;
using New = Shop.Billing.Fixed;

public class RateTests
{
    private sealed class FakeApi(Func<CancellationToken, Task<HttpResponseMessage>> reply) : HttpMessageHandler
    {
        public int Calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Interlocked.Increment(ref Calls);
            return reply(ct);
        }
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static HttpClient Client(HttpMessageHandler handler) =>
        new(handler) { BaseAddress = new Uri("http://rates.test/") };

    private static FakeApi Failing() => new(_ =>
        Task.FromResult(Json(HttpStatusCode.ServiceUnavailable, """{"error":"unavailable"}""")));

    [Fact]
    public async Task Original_returns_and_caches_zero_on_error()
    {
        var api = Failing();
        var service = new Old.RateService(Client(api), TimeProvider.System);
        var ct = TestContext.Current.CancellationToken;

        Assert.Equal(0m, await service.GetRateAsync("USD", "EUR", ct));
        Assert.Equal(0m, await service.GetRateAsync("USD", "EUR", ct));
        Assert.Equal(1, api.Calls);
    }

    [Fact]
    public async Task Fixed_throws_on_error_and_does_not_cache()
    {
        var api = Failing();
        var service = new New.RateService(Client(api), TimeProvider.System);
        var ct = TestContext.Current.CancellationToken;

        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetRateAsync("USD", "EUR", ct));
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetRateAsync("USD", "EUR", ct));
        Assert.Equal(2, api.Calls);
    }

    [Fact]
    public async Task Original_does_not_cancel_the_request()
    {
        var release = new TaskCompletionSource<HttpResponseMessage>();
        var service = new Old.RateService(Client(new FakeApi(ct => release.Task.WaitAsync(ct))), TimeProvider.System);
        using var cts = new CancellationTokenSource();

        var call = service.GetRateAsync("USD", "EUR", cts.Token);
        cts.Cancel();

        Assert.False(call.IsCompleted);
        release.SetResult(Json(HttpStatusCode.OK, """{"rate":2}"""));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
    }

    [Fact]
    public async Task Fixed_cancels_the_request()
    {
        var release = new TaskCompletionSource<HttpResponseMessage>();
        var service = new New.RateService(Client(new FakeApi(ct => release.Task.WaitAsync(ct))), TimeProvider.System);
        using var cts = new CancellationTokenSource();

        var call = service.GetRateAsync("USD", "EUR", cts.Token);
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => call.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Original_returns_before_the_conversion_is_done()
    {
        var release = new TaskCompletionSource<HttpResponseMessage>();
        var service = new Old.RateService(Client(new FakeApi(_ => release.Task)), TimeProvider.System);

        var result = await service.ConvertAllAsync(
            [new("USD", 10m)], "EUR", TestContext.Current.CancellationToken);

        Assert.Empty(result);
        release.SetResult(Json(HttpStatusCode.OK, """{"rate":2}"""));
    }

    [Fact]
    public async Task Fixed_returns_every_amount_in_order()
    {
        var api = new FakeApi(_ => Task.FromResult(Json(HttpStatusCode.OK, """{"rate":2}""")));
        var service = new New.RateService(Client(api), TimeProvider.System);

        var result = await service.ConvertAllAsync(
            [new("USD", 10m), new("GBP", 20m)], "EUR", TestContext.Current.CancellationToken);

        Assert.Equal([20m, 40m], result);
    }
}

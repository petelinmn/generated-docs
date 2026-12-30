using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.TestHost;
using Solutions;

namespace Tests;

public class SolutionsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public void S01_counter_with_tags() =>
        Assert.Equal(["shop.orders=1 [region:eu]", "shop.orders=2 [region:us]"], Exercises.RecordOrders());

    [Fact]
    public async Task S02_liveness_and_readiness()
    {
        var db = new DatabaseState { IsUp = false };
        await using var app = await TestApp.StartAsync(s => Exercises.AddHealth(s, db), Exercises.MapHealth);
        var http = app.GetTestClient();

        Assert.Equal("Healthy", await http.GetStringAsync("/health/live", Ct));
        var ready = await http.GetAsync("/health/ready", Ct);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
        Assert.Equal("Unhealthy", await ready.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public void S03_nested_spans() =>
        Assert.Equal(
            [
                "SaveToDb parent=PlaceOrder status=Unset kind=Internal",
                "Notify parent=PlaceOrder status=Error kind=Internal",
                "PlaceOrder parent=- status=Unset kind=Server",
            ],
            Exercises.NestedSpans());

    [Fact]
    public async Task S04_one_trace_across_http()
    {
        var spans = new List<Activity>();
        string body;
        await using (var app = await TestApp.StartAsync(
            s => Exercises.AddTracedHttp(s, spans), Exercises.MapTracedHttp, loopback: true))
        {
            using var http = new HttpClient(new SocketsHttpHandler { ActivityHeadersPropagator = null });
            body = await http.GetStringAsync(app.Urls.First() + "/outer", Ct);
            await app.StopAsync(Ct);                      // server spans are finished after the response is sent
        }

        var traceId = Assert.Single(spans, s => s.OperationName == "business-work").TraceId;
        Assert.Contains(traceId.ToString(), body);
        Assert.Equal(4, spans.Count(s => s.TraceId == traceId));   // /outer, business-work, client call, /inner
    }

    [Fact]
    public void S05_in_memory_exporters_receive_data()
    {
        var (spans, metrics) = Exercises.ExportInMemory();

        var span = Assert.Single(spans);
        Assert.Equal("Checkout", span.OperationName);
        Assert.Equal("ann", span.GetTagItem("user"));
        Assert.Contains(metrics, m => m.Name == "shop.orders");
    }
}

// Task 08: each problem is shown on the original code and checked on the fixed one.
using System.Net;
using Old = Shop.Notifications;
using New = Shop.Notifications.Fixed;

public class NotifierTests
{
    // Every delay elapses at once, and its length is remembered.
    private sealed class InstantTime : TimeProvider
    {
        public List<TimeSpan> Delays { get; } = [];

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            Delays.Add(dueTime);
            return System.CreateTimer(callback, state, TimeSpan.Zero, period);
        }
    }

    private sealed class Api(params HttpStatusCode[] replies) : HttpMessageHandler
    {
        public int Calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var status = replies[Math.Min(Calls, replies.Length - 1)];
            Calls++;
            return Task.FromResult(new HttpResponseMessage(status));
        }
    }

    private static HttpClient Client(Api api) => new(api) { BaseAddress = new Uri("http://notify.test/") };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Retry_after_a_temporary_failure()
    {
        var oldApi = new Api(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);
        var newApi = new Api(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);

        var old = await new Old.Notifier(Client(oldApi), new InstantTime()).SendAsync(new("u", "hi"), Ct);
        var fix = await new New.Notifier(Client(newApi), new InstantTime()).SendAsync(new("u", "hi"), Ct);

        // The second send of the same request object throws, and the empty catch hides it.
        Assert.False(old);
        Assert.Equal(1, oldApi.Calls);
        Assert.True(fix);
        Assert.Equal(2, newApi.Calls);
    }

    [Fact]
    public async Task Number_of_attempts_and_pauses()
    {
        var oldTime = new InstantTime();
        var newTime = new InstantTime();

        await new Old.Notifier(Client(new Api(HttpStatusCode.BadGateway)), oldTime).SendAsync(new("u", "hi"), Ct);
        await new New.Notifier(Client(new Api(HttpStatusCode.BadGateway)), newTime).SendAsync(new("u", "hi"), Ct);

        // Task.Delay with a zero length does not create a timer, so only real pauses are recorded.
        Assert.Equal([1, 2, 3], oldTime.Delays.Select(d => d.TotalSeconds));
        Assert.Equal([1, 2], newTime.Delays.Select(d => d.TotalSeconds));
    }

    [Fact]
    public async Task Permanent_error()
    {
        var oldTime = new InstantTime();
        var api = new Api(HttpStatusCode.BadRequest);

        await new Old.Notifier(Client(new Api(HttpStatusCode.BadRequest)), oldTime).SendAsync(new("u", "hi"), Ct);
        await new New.Notifier(Client(api), new InstantTime()).SendAsync(new("u", "hi"), Ct);

        Assert.NotEmpty(oldTime.Delays);
        Assert.Equal(1, api.Calls);
    }

    [Fact]
    public async Task Error_in_the_configuration()
    {
        // Without BaseAddress a relative address cannot be sent: a mistake that retries cannot fix.
        var old = new Old.Notifier(new HttpClient(new Api(HttpStatusCode.OK)), new InstantTime());
        var fix = new New.Notifier(new HttpClient(new Api(HttpStatusCode.OK)), new InstantTime());

        Assert.False(await old.SendAsync(new("u", "hi"), Ct));
        await Assert.ThrowsAsync<InvalidOperationException>(() => fix.SendAsync(new("u", "hi"), Ct));
    }
}

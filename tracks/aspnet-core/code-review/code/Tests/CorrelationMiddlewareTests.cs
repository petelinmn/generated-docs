// Task 02: each problem is shown on the original code and checked on the fixed one.
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Logging.Abstractions;
using Old = Review.Correlation;
using New = Review.Correlation.Fixed;

public class CorrelationMiddlewareTests
{
    private static async Task<HttpClient> Start<T>() where T : class
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        var app = builder.Build();
        app.UseMiddleware<T>();
        app.MapGet("/ok", () => "fine");
        app.MapGet("/stream", async (HttpContext context) =>
        {
            await context.Response.WriteAsync("first part ");
            await context.Response.Body.FlushAsync();
            await context.Response.WriteAsync("second part");
        });
        app.MapGet("/boom", () => { throw new InvalidOperationException("secret connection string"); });
        await app.StartAsync();
        return app.GetTestClient();
    }

    private static HttpRequestMessage Get(string path, string? id = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (id is not null)
        {
            request.Headers.Add("X-Correlation-Id", id);
        }
        return request;
    }

    private static async Task<HttpContext> RunOriginal(RequestDelegate next, string? id = null)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        if (id is not null)
        {
            context.Request.Headers["X-Correlation-Id"] = id;
        }
        await new Old.CorrelationMiddleware(next, NullLogger<Old.CorrelationMiddleware>.Instance).InvokeAsync(context);
        return context;
    }

    [Fact]
    public async Task The_header_is_set_after_the_body_has_started()
    {
        // through a real server every response with a body fails: the headers have already gone
        var original = await Start<Old.CorrelationMiddleware>();
        await Assert.ThrowsAsync<HttpRequestException>(() => original.SendAsync(Get("/ok", "abc")));
        await Assert.ThrowsAsync<HttpRequestException>(() => original.SendAsync(Get("/stream", "abc")));

        var response = await (await Start<New.CorrelationMiddleware>()).SendAsync(Get("/stream", "abc"));
        Assert.Equal("abc", response.Headers.GetValues("X-Correlation-Id").Single());
        Assert.Equal("first part second part", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_incoming_id_is_not_checked()
    {
        var huge = new string('x', 5000);
        var context = await RunOriginal(_ => Task.CompletedTask, huge);
        Assert.Equal(huge, context.Response.Headers["X-Correlation-Id"].ToString());

        var response = await (await Start<New.CorrelationMiddleware>()).SendAsync(Get("/ok", huge));
        Assert.True(Guid.TryParse(response.Headers.GetValues("X-Correlation-Id").Single(), out _));
    }

    [Fact]
    public async Task An_error_is_reported_as_ok_and_leaks_the_message()
    {
        var context = await RunOriginal(_ => throw new InvalidOperationException("secret connection string"));
        Assert.Equal(200, context.Response.StatusCode);
        context.Response.Body.Position = 0;
        Assert.Contains("secret connection string", await new StreamReader(context.Response.Body).ReadToEndAsync());

        var response = await (await Start<New.CorrelationMiddleware>()).SendAsync(Get("/boom"));
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.DoesNotContain("secret", await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.Contains("X-Correlation-Id"));
    }

    [Fact]
    public async Task A_client_abort_becomes_an_error()
    {
        static HttpContext Aborted()
        {
            var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            var context = new DefaultHttpContext { RequestAborted = cancelled.Token };
            context.Response.Body = new MemoryStream();
            return context;
        }
        static Task Cancel(HttpContext context) => throw new OperationCanceledException(context.RequestAborted);

        var before = Aborted();
        await new Old.CorrelationMiddleware(Cancel, NullLogger<Old.CorrelationMiddleware>.Instance).InvokeAsync(before);
        Assert.NotEqual(0, before.Response.Body.Length);

        var after = Aborted();
        await new New.CorrelationMiddleware(Cancel, NullLogger<New.CorrelationMiddleware>.Instance).InvokeAsync(after);
        Assert.Equal(0, after.Response.Body.Length);
    }
}

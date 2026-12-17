using System.Text.RegularExpressions;

namespace Review.Correlation.Fixed;

public sealed partial class CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
{
    public const string Header = "X-Correlation-Id";

    [GeneratedRegex("^[A-Za-z0-9-]{1,64}$")]
    private static partial Regex ValidId();

    public async Task InvokeAsync(HttpContext context)
    {
        var incoming = context.Request.Headers[Header].FirstOrDefault();
        var id = incoming is not null && ValidId().IsMatch(incoming) ? incoming : Guid.NewGuid().ToString();

        // The header is added when the response starts, so it is there even after the body began
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[Header] = id;
            return Task.CompletedTask;
        });

        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The client left: nobody is waiting for the answer
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            logger.LogError(ex, "Request {Id} failed", id);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                new { title = "An unexpected error occurred.", status = 500 },
                options: null,
                contentType: "application/problem+json");
        }
    }
}

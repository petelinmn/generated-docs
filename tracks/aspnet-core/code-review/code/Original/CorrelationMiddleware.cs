namespace Review.Correlation;

public sealed class CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
{
    public const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var id = context.Request.Headers[Header].FirstOrDefault() ?? Guid.NewGuid().ToString();

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError("Request {Id} failed: {Message}", id, ex.Message);
            context.Response.StatusCode = StatusCodes.Status200OK;
            await context.Response.WriteAsync(ex.ToString());
        }

        context.Response.Headers[Header] = id;
    }
}

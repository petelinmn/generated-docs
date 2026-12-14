// Example: measuring every message that comes from the browser.
// Module: blazor/17-interactive-server-in-depth (expert)
using System.Diagnostics;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed class Ex04_ActivityTimer(ILogger<Ex04_ActivityTimer> logger) : CircuitHandler
{
    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) => async context =>
    {
        var started = Stopwatch.GetTimestamp();
        await next(context);
        var elapsed = Stopwatch.GetElapsedTime(started);
        if (elapsed > TimeSpan.FromMilliseconds(100))
        {
            logger.LogWarning("Slow activity in circuit {CircuitId}: {Elapsed}", context.Circuit.Id, elapsed);
        }
    };
}

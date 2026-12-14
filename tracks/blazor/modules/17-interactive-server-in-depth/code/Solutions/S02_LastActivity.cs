// Solution: exercise 2 - remember when the user was last active.
// Module: blazor/17-interactive-server-in-depth (exercises)
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Solutions;

// Register as scoped, both as itself and as CircuitHandler: one instance per circuit.
public sealed class S02_LastActivity(TimeProvider time) : CircuitHandler
{
    public DateTimeOffset LastSeen { get; private set; } = time.GetUtcNow();

    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) => context =>
    {
        LastSeen = time.GetUtcNow();
        return next(context);
    };
}

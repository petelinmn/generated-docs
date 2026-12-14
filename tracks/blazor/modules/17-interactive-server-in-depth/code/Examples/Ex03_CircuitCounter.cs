// Example: how many circuits are open and connected.
// Module: blazor/17-interactive-server-in-depth (advanced)
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Examples;

public sealed class CircuitStats
{
    private int open;
    private int connected;

    public int Open => open;
    public int Connected => connected;

    public void AddOpen(int delta) => Interlocked.Add(ref open, delta);
    public void AddConnected(int delta) => Interlocked.Add(ref connected, delta);
}

public sealed class Ex03_CircuitCounter(CircuitStats stats) : CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddOpen(1);
        return Task.CompletedTask;
    }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddConnected(1);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddConnected(-1);
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddOpen(-1);
        return Task.CompletedTask;
    }
}

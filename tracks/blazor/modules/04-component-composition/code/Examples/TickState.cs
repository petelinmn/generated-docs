// Example: a root-level cascading value and the source that announces its changes.
// Module: blazor/04-component-composition (expert)
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class TickState
{
    public int Ticks { get; set; }
}

public sealed class Ticker
{
    public Ticker() => Source = new CascadingValueSource<TickState>(State, isFixed: false);

    public TickState State { get; } = new();

    public CascadingValueSource<TickState> Source { get; }

    public Task TickAsync()
    {
        State.Ticks++;
        // Without this call subscribers keep showing the old number.
        return Source.NotifyChangedAsync();
    }
}

public static class TickRegistration
{
    public static IServiceCollection AddTicker(this IServiceCollection services) =>
        services
            .AddScoped<Ticker>()
            .AddCascadingValue(sp => sp.GetRequiredService<Ticker>().Source);
}

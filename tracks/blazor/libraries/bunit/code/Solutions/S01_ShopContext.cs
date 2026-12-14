// Solution: exercise 1 - a reusable setup for many tests.
// Module: blazor/libraries/bunit (exercises)
using Microsoft.Extensions.DependencyInjection;

namespace Solutions;

public interface IClock
{
    DateTime Now { get; }
}

public sealed class FixedClock(DateTime now) : IClock
{
    public DateTime Now => now;
}

// Test classes inherit this instead of repeating the registrations.
public abstract class ShopContext : BunitContext
{
    protected ShopContext()
    {
        Services.AddSingleton<IClock>(new FixedClock(new DateTime(2026, 1, 2, 3, 4, 0)));
        JSInterop.SetupVoid("analytics.track", _ => true);
    }
}

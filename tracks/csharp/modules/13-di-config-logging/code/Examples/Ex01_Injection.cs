// Example: constructor injection through the container
// Module: csharp/13-di-config-logging (basics)
// Tests: dotnet test --filter "FullyQualifiedName~InjectionTests"
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public interface IClock { DateTime Now { get; } }
public class FakeClock(DateTime now) : IClock { public DateTime Now { get; } = now; }
public class SystemClock : IClock { public DateTime Now => DateTime.Now; }

public class GreetingService(IClock clock)      // the dependency comes from outside
{
    public string Greet(string n) => (clock.Now.Hour < 12 ? "Good morning, " : "Hello, ") + n;
}

public static class Injection
{
    public static string Greet(int hour, string name)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IClock>(new FakeClock(new DateTime(2026, 1, 1, hour, 0, 0)));
        services.AddTransient<GreetingService>();             // the container builds it and passes IClock itself
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<GreetingService>().Greet(name);
    }
}

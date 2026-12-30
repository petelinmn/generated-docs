using Examples;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Tests;

public class InjectionTests
{
    [Theory]
    [InlineData(9, "Good morning, Ann")]
    [InlineData(15, "Hello, Ann")]
    public void Container_injects_the_clock(int hour, string expected) =>
        Assert.Equal(expected, Injection.Greet(hour, "Ann"));
}

public class LifetimeTests
{
    [Fact]
    public void Instances_per_lifetime() =>
        Assert.Equal("singleton=1 scoped=2 transient=4", Lifetimes.Count(scopes: 2, resolutionsPerScope: 2));
}

public class ConfigurationTests
{
    [Fact]
    public void Later_source_wins()
    {
        var cfg = Configurations.Layered();
        Assert.Equal("override", cfg["Mail:Host"]);
        Assert.Equal("25", cfg["Mail:Port"]);
    }

    [Fact]
    public void Environment_variables_with_a_prefix()
    {
        // A unique prefix keeps the test independent of the machine's environment.
        const string prefix = "LEARN13__";
        Environment.SetEnvironmentVariable(prefix + "Mail__Host", "fromenv");
        try
        {
            Assert.Equal("fromenv", Configurations.FromEnvironment(prefix)["Mail:Host"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(prefix + "Mail__Host", null);
        }
    }

    [Fact]
    public void Command_line() => Assert.Equal("cli", Configurations.FromCommandLine("--Mail:Host=cli")["Mail:Host"]);
}

public class OptionsTests
{
    [Fact]
    public void Section_binds_over_defaults() =>
        Assert.Equal("mail.local:25", OptionsDemo.Target(new() { ["Mail:Host"] = "mail.local" }));
}

public class LoggingTests
{
    private sealed class Recorder : ILoggerProvider, ILogger
    {
        public List<(string Message, Dictionary<string, object?> Properties)> Entries { get; } = [];
        public ILogger CreateLogger(string categoryName) => this;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> format) =>
            Entries.Add((format(state, error),
                ((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(p => p.Key, p => p.Value)));
        public void Dispose() { }
    }

    [Fact]
    public void Template_keeps_named_properties()
    {
        var recorder = new Recorder();
        using var factory = LoggerFactory.Create(b => b.AddProvider(recorder));

        new PurchaseService(factory.CreateLogger<PurchaseService>()).Place(7, 3);

        var entry = Assert.Single(recorder.Entries);
        Assert.Equal("User 7 bought 3 items", entry.Message);
        Assert.Equal(7, entry.Properties["UserId"]);
        Assert.Equal(3, entry.Properties["Count"]);
    }
}

public class HostTests
{
    [Fact]
    public async Task Hosted_service_runs_and_stops_the_host() =>
        Assert.Equal(1, await HostDemo.RunOnceAsync(TestContext.Current.CancellationToken));
}

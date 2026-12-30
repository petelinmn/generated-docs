using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_greeting() =>
        Assert.Equal("Good morning, Ann", Exercises.Greet(new DateTime(2026, 1, 1, 9, 0, 0), "Ann"));

    [Fact]
    public void S02_lifetimes() => Assert.Equal("singleton=1 scoped=2 transient=4", Exercises.CountInstances());

    [Fact]
    public async Task S03_valid_options_start()
    {
        using var host = Exercises.BuildSmtpHost(new() { ["Smtp:Host"] = "mail.local", ["Smtp:Port"] = "587" });
        await host.StartAsync(TestContext.Current.CancellationToken);
        Assert.Equal("mail.local", host.Services.GetRequiredService<IOptions<SmtpOptions>>().Value.Host);
        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task S03_invalid_options_fail_on_start()
    {
        using var host = Exercises.BuildSmtpHost(new() { ["Smtp:Port"] = "0" });
        var error = await Assert.ThrowsAsync<OptionsValidationException>(
            () => host.StartAsync(TestContext.Current.CancellationToken));
        Assert.Equal(2, error.Failures.Count());
    }

    [Fact]
    public void S04_scope_per_operation() => Assert.Equal("db#1 db#2", Exercises.CleanTwice());

    [Fact]
    public void S05_decorator() =>
        Assert.Equal(("placed book", "before book | after placed book"), Exercises.PlaceWithLogging("book"));
}

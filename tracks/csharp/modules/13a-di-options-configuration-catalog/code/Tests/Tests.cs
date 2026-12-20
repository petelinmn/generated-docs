using Examples;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Solutions;
using static Examples.Validation;

public class RegistrationTests
{
    [Fact]
    public void Basic_lifetimes()
    {
        using var sp = Registration.BuildBasic();
        Assert.Same(sp.GetRequiredService<Registration.IClock>(), sp.GetRequiredService<Registration.IClock>());
        Assert.NotSame(sp.GetRequiredService<Registration.Save>(), sp.GetRequiredService<Registration.Save>());
    }

    [Fact] public void Last_registration_wins() => Assert.Equal(("save", "validate,save"), Registration.Multiple());
    [Fact] public void TryAdd_and_TryAddEnumerable() => Assert.Equal(2, Registration.TryAddCounts());
    [Fact] public void Replace_and_RemoveAll() => Assert.Equal("save, after RemoveAll: 0", Registration.ReplaceAndRemove());
    [Fact] public void Forwarding_shares_the_instance() => Assert.Equal((false, true), Registration.Forwarding());
    [Fact] public void Open_generic_and_closed() => Assert.Equal(("Repository`1", "AuditedRepository", 2), Registration.OpenGeneric());
}

public class ResolutionTests
{
    [Fact] public void Longest_constructor() => Assert.Equal(("(Dependency)", "dependency=null, retries=3"), Resolution.Select());
    [Fact] public void Activator() => Assert.Equal(("import", "export"), Resolution.Activate());
    [Fact] public void IsService_does_not_create() => Assert.Equal((true, false, true), Resolution.IsService());
}

public class ScopesTests
{
    [Fact]
    public async Task Each_run_gets_a_new_scope()
    {
        using var sp = new ServiceCollection().AddScoped<Scopes.UnitOfWork>().AddSingleton<Scopes.Worker>()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        var worker = sp.GetRequiredService<Scopes.Worker>();
        Assert.NotEqual(await worker.RunOnceAsync(), await worker.RunOnceAsync());
    }

    [Fact] public void Captive_dependency_is_detected() => Assert.Contains("Cannot consume scoped service", Scopes.CaptiveError());
    [Fact] public void Dependents_are_disposed_first() => Assert.Equal(["Transaction", "Connection"], Scopes.DisposalOrder());
    [Fact] public async Task Sync_scope_rejects_async_only_service() => Assert.Contains("only implements IAsyncDisposable", await Scopes.AsyncDisposalAsync());

    [Fact]
    public void Transient_disposables_are_kept_until_the_provider_is_disposed()
    {
        var log = new Scopes.Log();
        var sp = new ServiceCollection().AddSingleton(log).AddTransient<Scopes.Connection>().BuildServiceProvider();
        for (var i = 0; i < 3; i++) sp.GetRequiredService<Scopes.Connection>();
        Assert.Empty(log.Entries);
        sp.Dispose();
        Assert.Equal(3, log.Entries.Count);
    }

    [Fact]
    public void Singleton_factory_resolves_from_the_root()
    {
        using var sp = new ServiceCollection().AddScoped<Scopes.UnitOfWork>()
            .AddSingleton(p => new Scopes.Cache(p.GetRequiredService<Scopes.UnitOfWork>()))
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = sp.CreateScope();
        var e = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<Scopes.Cache>());
        Assert.Contains("from root provider", e.Message);
    }
}

public class KeyedTests
{
    [Fact] public void Keyed_registrations() => Assert.Equal(("disk", "memory", true), Keyed.Basic());
    [Fact] public void AnyKey_creates_per_key() => Assert.Equal(("eu", "us", true), Keyed.AnyKey());
    [Fact] public void FromKeyedServices_inherits_the_key() => Assert.True(Keyed.InheritKey());
}

public class PatternsTests
{
    [Fact] public void Decorator_wraps() => Assert.Equal("Hello, Ann!", Patterns.Decorator());
    [Fact] public void Factory_creates_with_arguments() => Assert.StartsWith("pdf report", Patterns.Factory());
    [Fact] public void Lazy_defers_creation() => Assert.Equal((0, 1), Patterns.LazyDependency());
}

public class ConfigurationSourcesTests
{
    [Fact] public void Later_sources_win() => Assert.Equal(("from-memory", "25", "noreply@x.y"), ConfigurationSources.Layers());
    [Fact] public void Command_line_forms() => Assert.Equal(["Key=val", "Mail:Host=a", "Port=25", "Verbose=x"], ConfigurationSources.CommandLine());
    [Fact] public void Environment_variables() => Assert.Equal(("env-host", "587"), ConfigurationSources.EnvironmentVariables());

    [Fact]
    public void File_providers()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        try { Assert.Equal(("ini", "25", "pw"), ConfigurationSources.Files(dir)); }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void Binding()
    {
        var s = ConfigurationSources.Bind();
        Assert.Equal("api", s.Host);
        Assert.Equal(ConfigurationSources.Mode.Safe, s.Mode);
        Assert.Equal(new ConfigurationSources.Retry(3, TimeSpan.FromSeconds(2)), s.Retry);
        Assert.Equal(["default", "a", "b"], s.Tags);        // lists are appended to
        Assert.Equal(100, s.Limits["read"]);
    }

    [Fact]
    public void GetValue_converts_or_throws()
    {
        var (port, fallback, error) = ConfigurationSources.GetValue();
        Assert.Equal((8080, 42), (port, fallback));
        Assert.Contains("'abc' at 'Bad'", error);
    }

    [Fact] public void Unknown_keys_can_be_rejected() => Assert.Contains("'Dealy'", ConfigurationSources.UnknownKey());
}

public class CustomProviderTests
{
    [Fact] public void Provider_raises_change_token() => Assert.Equal(("red", "blue", 1), CustomProvider.Watch());
    [Fact] public void Indexer_set_does_not_notify() => Assert.Equal((0, 1), CustomProvider.IndexerDoesNotNotify());
}

public class OptionsBasicsTests
{
    [Fact] public void BindConfiguration() => Assert.Equal(("smtp", 587), OptionsBasics.Bind());
    [Fact] public void PostConfigure_runs_last() => Assert.Equal(("first,all,second,post", "all,backup"), OptionsBasics.ApplyOrder());
    [Fact] public void Named_options_have_no_typo_protection() => Assert.Equal(("smtp1", "smtp2", "''"), OptionsBasics.Named());
    [Fact] public void Only_snapshot_and_monitor_see_changes() => Assert.Equal((1, 2, 2), OptionsBasics.Reload());
    [Fact] public void OnChange_fires() => Assert.Equal(9, OptionsBasics.OnChange());
}

public class ValidationTests
{
    [Fact]
    public void Data_annotations_collect_all_failures()
    {
        var failures = DataAnnotations();
        Assert.Contains(failures, f => f.Contains("'Name'"));
        Assert.Contains(failures, f => f.Contains("'Retries'"));
        Assert.Contains("At least one fallback is required.", failures);
    }

    [Fact]
    public void Generated_validator_checks_nested_members()
    {
        var failures = Generated();
        Assert.Contains(failures, f => f.Contains("Fallbacks[0]"));
        Assert.Contains(failures, f => f.Contains("Primary"));
    }

    [Fact] public void Custom_validator() => Assert.Equal(["Retries require a primary URL."], Custom());

    [Fact]
    public async Task ValidateOnStart_fails_host_start()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        ValidateAtStartup(builder.Services);
        using var host = builder.Build();
        await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
    }

    [Fact]
    public async Task Async_validator_runs_at_startup_only()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        ValidateAsync(builder.Services, (_, _) => Task.FromResult(false));
        using var host = builder.Build();
        var early = Assert.Throws<OptionsValidationException>(() => host.Services.GetRequiredService<IOptions<ClientOptions>>().Value);
        Assert.Contains(early.Failures, f => f.Contains("asynchronous validator"));
        var e = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());
        Assert.Equal(["Primary URL is unreachable."], e.Failures);
    }
}

public class HostingTests
{
    [Fact]
    public async Task Lifecycle_order() => Assert.Equal(
        ["1.Starting", "2.Starting", "1.Start", "2.Start", "1.Started", "2.Started",
         "2.Stopping", "1.Stopping", "2.Stop", "1.Stop", "2.Stopped", "1.Stopped"],
        await Hosting.LifecycleAsync());

    [Fact]
    public void Validation_on_build_is_enabled_in_Development_only()
    {
        Assert.Equal("failed", Hosting.Build("Development"));
        Assert.Equal("built", Hosting.Build("Production"));
    }

    [Fact] public async Task Background_exception_stops_the_host() => Assert.True(await Hosting.StopsOnFailureAsync());
}

public class SolutionsTests
{
    private interface IText { string Get(); }
    private sealed class Plain : IText { public string Get() => "x"; }
    private sealed class Bracket(IText inner) : IText { public string Get() => $"[{inner.Get()}]"; }

    [Fact]
    public void Decorate_wraps_and_keeps_lifetime()
    {
        var services = new ServiceCollection().AddSingleton<IText, Plain>().Decorate<IText, Bracket>().Decorate<IText, Bracket>();
        using var sp = services.BuildServiceProvider();
        Assert.Equal("[[x]]", sp.GetRequiredService<IText>().Get());
        Assert.Same(sp.GetRequiredService<IText>(), sp.GetRequiredService<IText>());
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().Decorate<IText, Bracket>());
    }

    [Fact]
    public void Scan_registers_every_implementation()
    {
        using var sp = new ServiceCollection().AddImplementationsOf<IPaymentProvider>(typeof(CardPayments).Assembly).BuildServiceProvider();
        Assert.Equal(["CardPayments", "CashPayments"], sp.GetServices<IPaymentProvider>().Select(p => p.GetType().Name));
    }

    [Fact]
    public void Router_picks_by_key()
    {
        using var sp = PaymentRouter.Register(new ServiceCollection()).BuildServiceProvider();
        var router = sp.GetRequiredService<PaymentRouter>();
        Assert.Equal("cash:5", router.Charge("cash", 5));
        Assert.Throws<ArgumentException>(() => router.Charge("gold", 1));
    }

    [Fact]
    public void Lines_provider_loads_and_refreshes()
    {
        var text = "# comment\nMail__Host = a\n";
        var source = new LinesSource(() => text);
        var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(source).Build();
        Assert.Equal("a", config["Mail:Host"]);
        text = "Mail__Host=b";
        source.Provider!.Refresh();
        Assert.Equal("b", config["Mail:Host"]);
        text = "broken";
        Assert.Throws<FormatException>(() => source.Provider!.Refresh());
        Assert.Equal("b", config["Mail:Host"]);
    }

    [Fact]
    public void Pool_validator_reports_every_error()
    {
        var result = new PoolValidator().Validate(null, new PoolOptions { Min = 5, Max = 0, Timeout = TimeSpan.Zero });
        Assert.True(result.Failed);
        Assert.Equal(3, result.Failures!.Count());
        Assert.True(new PoolValidator().Validate(null, new PoolOptions()).Succeeded);
    }

    [Fact]
    public void Distinct_change_ignores_repeated_notifications()
    {
        var store = new CustomProvider.Store();
        store.Set("Max", "1");
        var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
        using var sp = new ServiceCollection().Configure<PoolOptions>(config).BuildServiceProvider();
        var seen = new List<int>();
        using var subscription = sp.GetRequiredService<IOptionsMonitor<PoolOptions>>().OnDistinctChange(o => o.Max, o => seen.Add(o.Max));
        store.Set("Max", "2");
        store.Set("Max", "2");
        store.Set("Max", "3");
        Assert.Equal([2, 3], seen);
    }
}

// Example: named options, configuration order and the three options interfaces.
// Module: csharp/13a-di-options-configuration-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~OptionsBasics"
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Examples;

public static class OptionsBasics
{
    #region bind
    public sealed class MailOptions
    {
        public const string Section = "Mail";
        public string Host { get; set; } = "";
        public int Port { get; set; } = 25;
    }

    public static (string Host, int Port) Bind()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "smtp", ["Mail:Port"] = "587" })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddOptions<MailOptions>().BindConfiguration(MailOptions.Section);
        using var sp = services.BuildServiceProvider();
        var o = sp.GetRequiredService<IOptions<MailOptions>>().Value;
        return (o.Host, o.Port);
    }
    #endregion

    #region order
    public static (string Default, string Named) ApplyOrder()
    {
        var calls = new List<string>();
        var services = new ServiceCollection();
        services.PostConfigure<MailOptions>(_ => calls.Add("post"));     // runs last although registered first
        services.Configure<MailOptions>(_ => calls.Add("first"));
        services.ConfigureAll<MailOptions>(_ => calls.Add("all"));
        services.Configure<MailOptions>("backup", _ => calls.Add("backup"));
        services.Configure<MailOptions>(_ => calls.Add("second"));
        using var sp = services.BuildServiceProvider();

        _ = sp.GetRequiredService<IOptions<MailOptions>>().Value;
        var def = string.Join(",", calls);
        calls.Clear();
        _ = sp.GetRequiredService<IOptionsMonitor<MailOptions>>().Get("backup");
        return (def, string.Join(",", calls));
    }
    #endregion

    #region named
    public static (string Primary, string Backup, string Unknown) Named()
    {
        var services = new ServiceCollection();
        services.Configure<MailOptions>("primary", o => o.Host = "smtp1");
        services.Configure<MailOptions>("backup", o => o.Host = "smtp2");
        using var sp = services.BuildServiceProvider();
        var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();
        return (monitor.Get("primary").Host, monitor.Get("backup").Host, $"'{monitor.Get("typo").Host}'"); // no error
    }
    #endregion

    #region reload
    public static (int Options, int Snapshot, int Monitor) Reload()
    {
        var store = new CustomProvider.Store();
        store.Set("Port", "1");
        var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
        var services = new ServiceCollection().Configure<MailOptions>(config);
        using var sp = services.BuildServiceProvider();

        var options = sp.GetRequiredService<IOptions<MailOptions>>();
        var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();
        _ = options.Value;
        _ = monitor.CurrentValue;

        store.Set("Port", "2");
        using var scope = sp.CreateScope();
        return (options.Value.Port,
                scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<MailOptions>>().Value.Port,
                monitor.CurrentValue.Port);
    }
    #endregion

    #region on-change
    public static int OnChange()
    {
        var store = new CustomProvider.Store();
        var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
        using var sp = new ServiceCollection().Configure<MailOptions>(config).BuildServiceProvider();
        var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();

        var seen = 0;
        using var subscription = monitor.OnChange((o, name) => seen = o.Port);   // dispose to unsubscribe
        store.Set("Port", "9");
        return seen;
    }
    #endregion
}

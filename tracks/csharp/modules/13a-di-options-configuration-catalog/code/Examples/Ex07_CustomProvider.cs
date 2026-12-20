// Example: writing a configuration provider and watching changes.
// Module: csharp/13a-di-options-configuration-catalog (expert)
// Tests: dotnet test --filter "FullyQualifiedName~CustomProvider"
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace Examples;

public static class CustomProvider
{
    #region provider
    public sealed class Store
    {
        private readonly Dictionary<string, string?> _values = new(StringComparer.OrdinalIgnoreCase);
        public event Action? Changed;
        public IReadOnlyDictionary<string, string?> Values => _values;
        public void Set(string key, string value) { _values[key] = value; Changed?.Invoke(); }
    }

    public sealed class StoreSource(Store store) : IConfigurationSource
    {
        public IConfigurationProvider Build(IConfigurationBuilder builder) => new StoreProvider(store);
    }

    public sealed class StoreProvider : ConfigurationProvider
    {
        private readonly Store _store;

        public StoreProvider(Store store)
        {
            _store = store;
            _store.Changed += () => { Load(); OnReload(); };   // OnReload fires the change token
        }

        public override void Load() => Data = new Dictionary<string, string?>(_store.Values, StringComparer.OrdinalIgnoreCase);
    }
    #endregion

    #region watch
    public static (string? First, string? Second, int Changes) Watch()
    {
        var store = new Store();
        store.Set("Feature:Color", "red");
        var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new StoreSource(store)).Build();

        var changes = 0;
        using var subscription = ChangeToken.OnChange(config.GetReloadToken, () => changes++);

        var first = config["Feature:Color"];
        store.Set("Feature:Color", "blue");
        return (first, config["Feature:Color"], changes);
    }

    public static (int AfterSet, int AfterReload) IndexerDoesNotNotify()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var changes = 0;
        using var subscription = ChangeToken.OnChange(config.GetReloadToken, () => changes++);
        config["Key"] = "value";                 // writes to providers, raises nothing
        var afterSet = changes;
        config.Reload();
        return (afterSet, changes);
    }
    #endregion
}

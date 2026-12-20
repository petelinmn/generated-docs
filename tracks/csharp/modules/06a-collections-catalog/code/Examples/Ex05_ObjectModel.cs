// Example: System.Collections.ObjectModel — Collection<T>, ObservableCollection<T>, KeyedCollection, read-only wrappers.
// Module: csharp/06a-collections-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~ObjectModel"
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace Examples;

#region validated
// Collection<T> is a base class with hooks: every Add/Insert/indexer set goes through InsertItem/SetItem.
public sealed class Tags : Collection<string>
{
    protected override void InsertItem(int index, string item) =>
        base.InsertItem(index, Normalize(item));

    protected override void SetItem(int index, string item) =>
        base.SetItem(index, Normalize(item));

    private static string Normalize(string tag) =>
        string.IsNullOrWhiteSpace(tag) ? throw new ArgumentException("empty tag") : tag.Trim().ToLowerInvariant();
}
#endregion

#region keyed
// KeyedCollection: a list with an index by a key taken from the item itself.
public sealed record Product(string Sku, string Name);

public sealed class Catalog : KeyedCollection<string, Product>
{
    protected override string GetKeyForItem(Product item) => item.Sku;
}
#endregion

public static class ObjectModel
{
    #region observable
    // ObservableCollection raises CollectionChanged for every change (UI binding, change tracking).
    public static List<string> Events()
    {
        var log = new List<string>();
        var items = new ObservableCollection<string>();
        items.CollectionChanged += (_, e) => log.Add(e.Action switch
        {
            NotifyCollectionChangedAction.Add => $"add {e.NewItems![0]} at {e.NewStartingIndex}",
            NotifyCollectionChangedAction.Remove => $"remove {e.OldItems![0]}",
            NotifyCollectionChangedAction.Move => $"move {e.OldStartingIndex}->{e.NewStartingIndex}",
            _ => e.Action.ToString().ToLowerInvariant(),
        });
        items.Add("a");
        items.Add("b");
        items.Move(1, 0);
        items.Remove("a");
        items.Clear();
        return log;
    }
    #endregion

    #region readonly
    // A read-only wrapper is a view: it sees later changes of the source.
    // A frozen or immutable copy does not.
    public static (int View, int Copy) ViewVersusCopy()
    {
        var source = new List<int> { 1, 2 };
        ReadOnlyCollection<int> view = source.AsReadOnly();
        IReadOnlyList<int> copy = [.. source];
        source.Add(3);
        return (view.Count, copy.Count);
    }
    #endregion
}

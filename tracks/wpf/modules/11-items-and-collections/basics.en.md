---
title: "Items and collections: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Items and collections: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Data binding](../05-data-binding/basics.en.md), [10 · Templates](../10-templates/basics.en.md) · **Time:** ~1 h

## What this module is about

The **OrderDesk** operator wants orders in alphabetical order, small ones hidden and grouping by city, without losing the original list. For this WPF puts a **collection view** between a collection and a list.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## ItemsControl

`ItemsControl` is the base "show many objects" element. `ListBox`, `ListView`, `ComboBox`, `TreeView`, `DataGrid` derive from it. Objects come from `ItemsSource`, the row look from [`ItemTemplate`](../10-templates/basics.en.md) or `DisplayMemberPath`.

## A collection view

A list binds not to the collection itself but to an `ICollectionView` over it. The view keeps order, filter, groups and the current item; the data stays untouched. Like a view over a database table.

```mermaid
flowchart LR
    C["ObservableCollection&lt;Order&gt;"] --> V["ICollectionView<br>sort · filter · group"] --> L["ListBox"]
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <ListBox x:Name="List" DisplayMemberPath="Customer" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace OrderDesk;

public record Order(string Customer, decimal Total, string City);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var orders = new ObservableCollection<Order>
        {
            new("Vera", 300m, "Kazan"), new("Anna", 1200m, "Moscow"),
            new("Boris", 75m, "Kazan"), new("Gleb", 500m, "Moscow"),
        };
        var view = CollectionViewSource.GetDefaultView(orders);
        List.ItemsSource = orders;
        Show("source", view);
        view.SortDescriptions.Add(new SortDescription(nameof(Order.Customer), ListSortDirection.Ascending));
        Show("sorted", view);
        view.Filter = o => ((Order)o).Total >= 100;
        Show("filtered", view);
        orders.Add(new Order("Boris Jr", 900m, "Kazan"));
        Show("added", view);
        Console.WriteLine($"collection order: {string.Join(", ", orders.Select(o => o.Customer))}");
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Order.City)));
        foreach (CollectionViewGroup group in view.Groups)
            Console.WriteLine($"group {group.Name}: {group.ItemCount}");
    }

    private void Show(string step, ICollectionView view) =>
        Console.WriteLine($"{step,-8} {string.Join(", ", view.Cast<Order>().Select(o => o.Customer))}" +
                          $"  (list: {List.Items.Count})");
}
```

```text
source   Vera, Anna, Boris, Gleb  (list: 4)
sorted   Anna, Boris, Gleb, Vera  (list: 4)
filtered Anna, Gleb, Vera  (list: 3)
added    Anna, Boris Jr, Gleb, Vera  (list: 4)
collection order: Vera, Anna, Boris, Gleb, Boris Jr
group Moscow: 2
group Kazan: 2
```

- `GetDefaultView` returns the same view the list already uses: the collection was given to `ItemsSource`, yet sorting applied.
- The added `Boris Jr` went to its place at once and passed the filter.
- The order of the collection itself did not change.
- Groups are listed in order of first appearance after sorting: `Moscow` with `Anna` comes first.

For groups to be visible on screen give the list a `GroupStyle`; `view.Groups` exists without it too.

## When to use

| Task | Better |
|---|---|
| sorting and filtering an on-screen list | `ICollectionView` |
| picking from millions of database rows | a server-side query ([EF Core](../../../entity-framework-core/overview.en.md)) |
| a table with columns and editing | `DataGrid` |

Assigning a new filtered collection works, but selection and scroll position are lost.

## Try it yourself

<details><summary>Change the filter to <code>Total &gt;= 500</code>. What does the <code>filtered</code> step print?</summary>

`Anna, Gleb`: `Vera` has 300.

</details>

<details><summary>An order's <code>Total</code> changes so that it fails the filter. Does it disappear by itself?</summary>

No: the filter is not re-evaluated on property changes. Call `view.Refresh()` or use live filtering (advanced level).

</details>

## Beginner mistakes

- ❌ Sorting the collection itself by moving items → ✅ `SortDescriptions`.
- ❌ `List<T>` when rows are added → ✅ `ObservableCollection<T>`.
- ❌ Expecting the filter to rerun after a property change → ✅ `Refresh()`.

## Summary

- `ItemsControl` is the basis of all lists.
- Sorting, filtering and grouping live in the view, not in the data.
- A collection has one default view shared by all lists.

**Next:** the operator types an amount — how to check input: [12 · Validation](../12-validation/basics.en.md).

## Related materials

- [Windows Forms: lists and input](../../../winforms/modules/04-lists-and-input/basics.en.md)
- [05 · Data binding](../05-data-binding/advanced.en.md)

## Sources

- [ItemsControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.itemscontrol)
- [CollectionView](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.collectionview)

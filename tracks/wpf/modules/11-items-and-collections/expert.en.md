---
title: "Items and collections: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Items and collections: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The container generator

`ItemContainerGenerator` connects objects and containers: `ContainerFromItem`, `ContainerFromIndex`, `ItemFromContainer`. Containers appear during layout, so there are none in the constructor; `StatusChanged` reports readiness, `ScrollIntoView` forces creation of the needed one. If an object is itself an element of the right type (a `ListBoxItem` in a `ListBox`), it serves as its own container.

## Reference

| Property | Purpose |
|---|---|
| `ItemsSource` / `Items` | the data; only one of the two can be used |
| `ItemTemplate`, `ItemTemplateSelector`, `DisplayMemberPath` | row look |
| `ItemsPanel` | layout of containers |
| `ItemContainerStyle` | style of containers |
| `GroupStyle` | group headers |
| `IsSynchronizedWithCurrentItem` | selection follows the view's current item |
| `SelectedItem`, `SelectedValue` + `SelectedValuePath` | selection |
| `VirtualizingPanel.ScrollUnit` | scroll by item or pixel |
| `AlternationCount` | striped rows |

The view depends on the source: for an `IList` it is a `ListCollectionView`, for a plain `IEnumerable` an internal wrapper. `ListCollectionView.CustomSort` with an `IComparer` is noticeably faster than `SortDescriptions`, which read properties through reflection.

## Pitfalls

1. Two lists of one collection share the default view: one's filter shows in the other.
2. A filter does not react to property changes.
3. `Items.Add` after `ItemsSource` is set throws.
4. `ContainerFromIndex` returns `null` for an invisible row.
5. Grouping without `VirtualizingPanel.IsVirtualizingWhenGrouping="True"` turns virtualization off.
6. Modifying a collection during enumeration or from a background thread is an exception.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `Standard` virtualization | simple row state | allocations while scrolling |
| `Recycling` | fewer allocations | state in controls leaks between rows |
| `DataGrid` | columns, editing, sorting | heavier than `ListBox` |

## Code review checklist

- Virtualization of long lists is preserved.
- No lists inside a `ScrollViewer`.
- Collection changes happen on the UI thread or are synchronized.
- The shared default view is used deliberately.
- The row template is light.
- Row state lives in the model.

## Interview questions

**1. What is `ICollectionView`?**

<details><summary>Answer</summary>

A layer over a collection: sorting, filtering, grouping, current item.

</details>

**2. Does sorting change the source collection?**

<details><summary>Answer</summary>

No.

</details>

**3. Why `ObservableCollection`?**

<details><summary>Answer</summary>

It notifies the list about additions and removals.

</details>

**4. What is UI virtualization?**

<details><summary>Answer</summary>

Containers only for visible rows.

</details>

**5. What breaks it?**

<details><summary>Answer</summary>

Infinite height, a custom panel, grouping without the setting.

</details>

**6. `ItemsControl` vs `ListBox`?**

<details><summary>Answer</summary>

`ListBox` adds selection, scrolling and virtualization.

</details>

**7. Trick: filtering one list changed another. Why?**

<details><summary>Answer</summary>

The shared default view.

</details>

**8. How do you add from a background thread?**

<details><summary>Answer</summary>

Through the `Dispatcher` or `EnableCollectionSynchronization`.

</details>

**9. What is an item container?**

<details><summary>Answer</summary>

The wrapper around an object in a list.

</details>

**10. Trick: why did `ContainerFromItem` return `null`?**

<details><summary>Answer</summary>

The row is not created: no layout yet or it is off screen.

</details>

## Cheat sheet

```text
view = CollectionViewSource.GetDefaultView(source)
view.SortDescriptions / Filter / GroupDescriptions / Refresh / DeferRefresh
VirtualizingPanel.VirtualizationMode="Recycling"
```

## Related materials

- [17 · Performance: expert](../17-performance/expert.en.md)

## Sources

- [ItemContainerGenerator](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.itemcontainergenerator)
- [ListCollectionView](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.listcollectionview)

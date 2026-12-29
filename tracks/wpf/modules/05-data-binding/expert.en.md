---
title: "Data binding: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How a binding works

`{Binding}` creates a `Binding` object, a description. For a concrete element property a `BindingExpression` is built from it: it finds the source, walks the path and subscribes to changes. For `INotifyPropertyChanged` objects the subscription uses **weak events**, so the source does not keep the window alive. For a property without notifications read through a `PropertyDescriptor`, with `OneWay` and `TwoWay` WPF may hold the source object with a strong reference — a known cause of leaks ([module 17](../17-performance/expert.en.md)).

The target of a binding must be a [dependency property](../07-dependency-properties/basics.en.md); the source may be any public property.

## Reference

| `Binding` property | Meaning |
|---|---|
| `Path` | path: `Customer.Address.City`, `Items[0]`, `/` is the current item of a collection |
| `Mode` | `Default`, `OneTime`, `OneWay`, `TwoWay`, `OneWayToSource` |
| `UpdateSourceTrigger` | `Default`, `PropertyChanged`, `LostFocus`, `Explicit` |
| `Converter`, `ConverterParameter`, `ConverterCulture` | conversion |
| `StringFormat` | format when the target takes a string |
| `FallbackValue`, `TargetNullValue` | substitute values |
| `Delay` | delay before writing to the source, ms |
| `IsAsync` | read the source on a background thread |
| `ValidatesOnDataErrors`, `ValidatesOnNotifyDataErrors`, `ValidationRules` | validation |

`ConverterParameter` is not a dependency property and cannot be bound: use `MultiBinding` for two values.

## Pitfalls

1. `TextBox.Text` writes to the source only on focus loss: a default button (Enter) may act on the old value.
2. Assigning to a property with a one-way binding removes the binding.
3. Replacing a whole collection needs `PropertyChanged`.
4. `ContextMenu` and `Popup` are in another tree: `ElementName` and `AncestorType` do not find window elements there.
5. `StringFormat` is not applied when the target is a button's `Content` (type `object`); use `ContentStringFormat`.
6. `PropertyChanged` with an empty or `null` name means "refresh everything".

## Trade-offs

| Choice | For | Against |
|---|---|---|
| converter | reusable | logic hidden in markup |
| computed model property | testable with a plain test | the model grows |
| `OneTime` | fewer subscriptions | sees no changes |

## Code review checklist

- The model notifies of all changing and computed properties.
- Collections that change on screen are `ObservableCollection<T>`.
- No assignments to properties that carry a binding.
- `UpdateSourceTrigger` is set for fields needed immediately.
- No binding errors in the debugger output.
- Culture of dates and numbers is chosen deliberately.

## Interview questions

**1. What must a source do for changes to reach the screen?**

<details><summary>Answer</summary>

`INotifyPropertyChanged` / `INotifyCollectionChanged` / dependency property.

</details>

**2. How does `OneWay` differ from `OneTime`?**

<details><summary>Answer</summary>

`OneTime` reads once (and on a `DataContext` change) and does not track property changes.

</details>

**3. What is the default `UpdateSourceTrigger` of `TextBox.Text`?**

<details><summary>Answer</summary>

`LostFocus`.

</details>

**4. Trick: does a wrong binding path throw?**

<details><summary>Answer</summary>

No, only a trace message.

</details>

**5. `FallbackValue` vs `TargetNullValue`?**

<details><summary>Answer</summary>

The first when no value can be obtained, the second when the value is `null`.

</details>

**6. What is `DataContext`?**

<details><summary>Answer</summary>

A property inherited down the tree, the default source of bindings.

</details>

**7. How do you bind to an ancestor's property?**

<details><summary>Answer</summary>

`RelativeSource={RelativeSource AncestorType=...}`.

</details>

**8. Can a plain CLR property be a binding target?**

<details><summary>Answer</summary>

No, the target must be a dependency property.

</details>

**9. Trick: what happens after `textBlock.Text = "x"` with a one-way binding?**

<details><summary>Answer</summary>

The binding is removed.

</details>

**10. Why `ObservableCollection` if there is `INotifyPropertyChanged`?**

<details><summary>Answer</summary>

Adding an item does not change the property holding the collection.

</details>

## Cheat sheet

```text
{Binding Path, Mode=, UpdateSourceTrigger=, Converter=, StringFormat=, FallbackValue=, TargetNullValue=}
sources: DataContext (default), ElementName, RelativeSource, Source
```

## Related materials

- [07 · Dependency properties](../07-dependency-properties/expert.en.md)
- [17 · Performance](../17-performance/expert.en.md)

## Sources

- [Binding sources overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/binding-sources-overview)
- [Weak event patterns](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/weak-event-patterns)

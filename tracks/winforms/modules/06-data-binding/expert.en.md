---
title: "Data binding: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

A form has a `BindingContext`: for each source it keeps a `CurrencyManager` (a list, with a position) or a `PropertyManager` (a single object). So controls of one form bound to one source stay in step, while two forms each have their own position.

## Reference

| Interface or type | What it gives |
|---|---|
| `INotifyPropertyChanged` | property updates |
| `IBindingList`, `BindingList<T>` | additions, removals, item changes |
| `IEditableObject` | undoing a row edit (`BeginEdit`, `CancelEdit`) |
| `IDataErrorInfo`, `INotifyDataErrorInfo` | model errors for `ErrorProvider` and the grid |
| `DataSourceUpdateMode` | `OnValidation` (default), `OnPropertyChanged`, `Never` |
| `ControlUpdateMode` | `OnPropertyChanged` (default), `Never` |

## Pitfalls

1. `List<T>` as a source does not report additions.
2. A field value reaches the object only after validation.
3. A parse error holds focus and keeps the form from closing.
4. `BindingList<T>` cannot sort or filter.
5. A string member name breaks on rename.
6. Changing a source from a background thread touches controls from the wrong thread.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| binding | little code, stays in sync | errors show only at run time |
| copying in code | explicit, debuggable | easy to forget a field |

## Code review checklist

- Changing lists are `BindingList<T>`.
- Models report changes.
- `nameof` instead of strings.
- `EndEdit` is called before saving.
- Data is not changed from a background thread.

## Interview questions

**1. Why `BindingSource` if you can bind to a list directly?**

<details><summary>Answer</summary>

One position, `AddNew`, events, swapping data without rebinding controls.

</details>

**2. How does `BindingList<T>` differ from `ObservableCollection<T>`?**

<details><summary>Answer</summary>

WinForms understands `IBindingList`; `ObservableCollection<T>` is `INotifyCollectionChanged`, which WinForms binding does not subscribe to.

</details>

**3. When does a field value reach the object by default?**

<details><summary>Answer</summary>

After validation, when focus leaves.

</details>

**4. What does `INotifyPropertyChanged` do?**

<details><summary>Answer</summary>

Tells binding a property changed.

</details>

**5. How do you do master-detail?**

<details><summary>Answer</summary>

`new BindingSource(master, nameof(Parent.Children))`.

</details>

**6. Trick: you added to a `List<T>` and the grid did not change. Why?**

<details><summary>Answer</summary>

`List<T>` does not notify.

</details>

**7. What is a `CurrencyManager`?**

<details><summary>Answer</summary>

The object holding the current position in a bound list.

</details>

**8. How do you let the user undo a row edit?**

<details><summary>Answer</summary>

Implement `IEditableObject`.

</details>

**9. How do you show "25.50 RUB" and store a number?**

<details><summary>Answer</summary>

The `Format` and `Parse` events.

</details>

**10. Trick: a form will not close and there is no `FormClosing` handler. What to check?**

<details><summary>Answer</summary>

A validation or parse error in the focused field.

</details>

## Cheat sheet

```text
source = new BindingSource { DataSource = new BindingList<T>() };
box.DataBindings.Add(nameof(box.Text), source, nameof(T.Name), true, DataSourceUpdateMode.OnPropertyChanged);
list.DataSource = source; list.DisplayMember = nameof(T.Name);
```

## Related materials

- [C#: events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)

## Sources

- [BindingContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingcontext)
- [BindingList](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.bindinglist-1)

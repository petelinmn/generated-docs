---
title: "Data binding"
lang: en
track: winforms
kind: module
doc: overview
slug: 06-data-binding
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Data binding connects a control property to an object property so values move by themselves. `BindingSource` holds a list and the "current row", `BindingList<T>` reports additions and removals, `INotifyPropertyChanged` reports property changes.

## Key ideas

- `DataBindings.Add(property, source, member)`.
- A list takes `DataSource` and `DisplayMember`.
- Without notifications the UI does not learn of changes.
- All controls on one source see the same current row.

## Minimal example

```csharp
var source = new BindingSource { DataSource = orders };
list.DataSource = source;
box.DataBindings.Add("Text", source, "Customer");
```

## When to use and when not

- ✅ Edit forms and tables.
- ❌ Showing a value once: just assign it.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `BindingSource`, `BindingList<T>`, `INotifyPropertyChanged` |
| [2. Advanced](advanced.en.md) | `Format`/`Parse`, master-detail, what does not update |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 06-data-binding level 5` |
| 6. Tests | not generated yet — `/learn winforms 06-data-binding level 6` |

## Related materials

- Prerequisites: [04 · Lists and input](../04-lists-and-input/overview.en.md), [05 · Forms and dialogs](../05-forms-and-dialogs/overview.en.md)
- Next: [07 · DataGridView](../07-datagridview/overview.en.md)
- [WPF: data binding](../../../wpf/modules/05-data-binding/basics.en.md)

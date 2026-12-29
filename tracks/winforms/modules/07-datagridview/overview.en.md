---
title: "DataGridView"
lang: en
track: winforms
kind: module
doc: overview
slug: 07-datagridview
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DataGridView

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`DataGridView` is an editable table. It is bound to a list of objects, columns are declared explicitly, cell appearance is changed with styles and events, input is validated before it reaches the object. There is a virtual mode for huge volumes.

## Key ideas

- `DataSource` + `DataPropertyName` tie columns to properties.
- `Value` is the data, `FormattedValue` is what is seen.
- An edit reaches the object after cell editing ends.
- `DataError` catches conversion errors.
- Click sorting needs a source that can sort.

## Minimal example

```csharp
var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = orders };
```

## When to use and when not

- ✅ Editable tables of objects.
- ❌ A plain one-column list — `ListBox`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | columns, binding, formatting, editing |
| [2. Advanced](advanced.en.md) | cell validation, `DataError`, sorting, virtual mode |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 07-datagridview level 5` |
| 6. Tests | not generated yet — `/learn winforms 07-datagridview level 6` |

## Related materials

- Prerequisites: [06 · Data binding](../06-data-binding/overview.en.md)
- Next: [08 · Validation](../08-validation/overview.en.md)

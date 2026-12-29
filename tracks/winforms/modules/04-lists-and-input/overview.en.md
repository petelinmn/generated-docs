---
title: "Lists and input"
lang: en
track: winforms
kind: module
doc: overview
slug: 04-lists-and-input
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Lists and input

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

For lists there are `ListBox`, `ListView` (rows with columns) and `TreeView` (a hierarchy); for input there are fields per data type: a choice from a set, masked text, a number, a date. The Tab order is set by `TabIndex`.

## Key ideas

- Pick a field that does not let a wrong value in.
- A `ListView` row is a `ListViewItem`; keep the data object in `Tag`.
- `ComboBox` shows `DisplayMember` and returns the object itself.
- `&` in a caption sets a mnemonic (Alt + letter).
- Huge lists have a virtual mode.

## Minimal example

```csharp
var list = new ListView { Dock = DockStyle.Fill, View = View.Details };
list.Columns.Add("Customer", 160);
list.Items.Add(new ListViewItem("Anna"));
```

## When to use and when not

- ✅ `ListView` for viewing rows with several columns.
- ❌ Cell editing is a job for [`DataGridView`](../07-datagridview/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `ListView`, `TreeView`, `ComboBox`, input fields, focus |
| [2. Advanced](advanced.en.md) | sorting, `BeginUpdate`, selection events, virtual mode |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 04-lists-and-input level 5` |
| 6. Tests | not generated yet — `/learn winforms 04-lists-and-input level 6` |

## Related materials

- Prerequisites: [02 · Controls and events](../02-controls-and-events/overview.en.md), [03 · Layout](../03-layout/overview.en.md)
- Next: [05 · Forms and dialogs](../05-forms-and-dialogs/overview.en.md)

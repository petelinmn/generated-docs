---
title: "Lists and input: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Lists and input: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

`ListBox`, `ComboBox`, `ListView` and `TreeView` wrap standard Windows controls. Before the handle exists, `Items` lives in managed memory; afterwards it is synchronized with the native control through messages. So part of the behavior (selection, notifications) appears only once the control is created.

## Reference

| `ListView` | Values |
|---|---|
| `View` | `LargeIcon` (default), `SmallIcon`, `List`, `Details`, `Tile` |
| `SelectionChanged` | `SelectedIndexChanged`, `ItemSelectionChanged`, `VirtualItemsSelectionRangeChanged` |
| `ColumnClick` | `e.Column` |
| `CheckBoxes` | `CheckedItems`, `ItemChecked` |
| `LabelEdit` | `AfterLabelEdit`, `e.CancelEdit` |

| `ComboBox` | What it does |
|---|---|
| `DropDownStyle` | `DropDown`, `DropDownList`, `Simple` |
| `SelectionChangeCommitted` | the user, not code, made the choice |
| `AutoCompleteMode` | suggestions while typing |
| `FormattingEnabled`, `FormatString` | display format |

| Mask character | Meaning |
|---|---|
| `0` | a digit, required |
| `9` | a digit or a space |
| `L`, `?` | a letter, required or optional |
| `A`, `a` | a letter or a digit |
| `\` | the next character literally |

## Pitfalls

1. `ListView.SelectedIndexChanged` fires twice when the row changes.
2. `ComboBox.SelectedIndexChanged` fires from code too; for user actions there is `SelectionChangeCommitted`.
3. One `ListViewItem` or `TreeNode` cannot be added to two controls: use `Clone()`.
4. `MaskedTextBox` does not reject incomplete input by itself.
5. `ListBox.Sorted = true` sorts by the displayed text and changes indices.
6. `ListView.SelectedItems` throws `InvalidOperationException` in virtual mode.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `ListView` | simple, icons and groups | no cell editing, no data binding |
| `DataGridView` | editing, binding | more complex, heavier |
| virtual mode | fast on large volumes | selection, sorting and search are your job |

## Code review checklist

- Data comes from `Tag`/`SelectedItem`, not from text.
- `Count` is checked before `SelectedItems[0]`.
- Bulk filling is wrapped in `BeginUpdate`/`EndUpdate`.
- Sorting compares values.
- `TabIndex` is set and follows input order.

## Interview questions

**1. How does `ListView` differ from `ListBox`?**

<details><summary>Answer</summary>

Columns, icons, groups; items are `ListViewItem`s, not arbitrary objects.

</details>

**2. Does `ListView` have a `DataSource` binding?**

<details><summary>Answer</summary>

No, rows are filled by code.

</details>

**3. Where do you keep the object behind a row?**

<details><summary>Answer</summary>

In `Tag`.

</details>

**4. Trick: why does a selection handler fail with `ArgumentOutOfRangeException`?**

<details><summary>Answer</summary>

The event arrived while the selection was being removed, and `SelectedItems` is empty.

</details>

**5. How do you sort a numeric column?**

<details><summary>Answer</summary>

Your own `IComparer` in `ListViewItemSorter`.

</details>

**6. Why `BeginUpdate`?**

<details><summary>Answer</summary>

So the control does not repaint after every added row.

</details>

**7. What is virtual mode?**

<details><summary>Answer</summary>

The control keeps only the row count and requests visible rows through an event.

</details>

**8. How do you tell a user's `ComboBox` choice from a code one?**

<details><summary>Answer</summary>

`SelectionChangeCommitted`.

</details>

**9. What defines the Tab order?**

<details><summary>Answer</summary>

`TabIndex` within a container, and `TabStop`.

</details>

**10. Trick: where does focus go on Alt + a `Label` letter?**

<details><summary>Answer</summary>

To the control following the label by `TabIndex`.

</details>

## Cheat sheet

```text
ListView: View=Details, Columns.Add, Items.Add(new ListViewItem([..]) { Tag = x })
TreeView: Nodes.Add("a").Nodes.Add("b"), AfterSelect -> e.Node
ComboBox: DisplayMember, ValueMember, SelectedItem, DropDownList
keyboard: TabIndex, TabStop, "&Name"
```

## Related materials

- [02 · Controls and events](../02-controls-and-events/expert.en.md)

## Sources

- [ComboBox.SelectionChangeCommitted](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox.selectionchangecommitted)
- [MaskedTextBox.Mask](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.maskedtextbox.mask)

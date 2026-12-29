---
title: "DataGridView: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 07-datagridview
part: 2
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DataGridView: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

Unlike `ListBox` or `ListView`, `DataGridView` does not wrap a native control: it paints cells itself. A cell is an object based on its column's template; rows stay shared where possible until accessed individually, which saves memory.

## Reference

| Events | When |
|---|---|
| `CellBeginEdit`, `CellEndEdit` | editing starts and ends |
| `CellValidating`, `RowValidating` | leaving a cell, a row |
| `CellValueChanged` | a value changed |
| `CurrentCellDirtyStateChanged` | the editor has an uncommitted change |
| `CellContentClick` | a click on a button, link, check box |
| `CellFormatting`, `CellParsing` | value to text and back |
| `CellPainting`, `RowPostPaint` | custom drawing |

| Property | Values |
|---|---|
| `EditMode` | `EditOnKeystrokeOrF2` (default), `EditOnEnter`, `EditOnF2`, `EditOnKeystroke`, `EditProgrammatically` |
| `SelectionMode` | `RowHeaderSelect` (default), `FullRowSelect`, `CellSelect`, `FullColumnSelect`, `ColumnHeaderSelect` |

## Pitfalls

1. A check box does not change the model until the cell is committed: call `CommitEdit` in `CurrentCellDirtyStateChanged`.
2. `CellValidating` is not raised by `EndEdit`.
3. Row index `-1` is the header: check it in `CellContentClick`.
4. `Sort` over a `BindingList<T>` throws `InvalidOperationException`.
5. Accessing `Rows[i]` in a big grid unshares the row.
6. `CellFormatting` may run many times for one cell.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| binding | little code | all objects in memory, no sorting out of the box |
| virtual mode | any volume | everything by hand |
| `DataTable` | sorting and filtering | no typed objects |

## Code review checklist

- `DataError` is handled.
- `RowIndex >= 0` is checked in click handlers.
- `EndEdit` before saving.
- No resource creation or database queries in painting handlers.
- Large volumes use virtual mode or paging.

## Interview questions

**1. How does `Value` differ from `FormattedValue`?**

<details><summary>Answer</summary>

The first is data, the second is what is shown.

</details>

**2. How do you get a row's object?**

<details><summary>Answer</summary>

`Rows[i].DataBoundItem`.

</details>

**3. Why does a header click not sort?**

<details><summary>Answer</summary>

The source does not support sorting.

</details>

**4. When does an edit reach the object?**

<details><summary>Answer</summary>

After the cell is committed.

</details>

**5. Trick: why does a check box state lag one click behind?**

<details><summary>Answer</summary>

The value is not committed; `CommitEdit` is needed.

</details>

**6. What is `DataError` for?**

<details><summary>Answer</summary>

To handle conversion and display errors.

</details>

**7. How do you show a million rows?**

<details><summary>Answer</summary>

`VirtualMode`, `RowCount`, `CellValueNeeded`.

</details>

**8. How do you color a row by a condition?**

<details><summary>Answer</summary>

`CellFormatting` + `e.CellStyle`.

</details>

**9. Trick: you called `EndEdit` and `CellValidating` is silent. A bug?**

<details><summary>Answer</summary>

No, validation runs when leaving the cell.

</details>

**10. What does `AutoGenerateColumns` do?**

<details><summary>Answer</summary>

Creates columns from the source's properties.

</details>

## Cheat sheet

```text
AutoGenerateColumns=false; new DataGridViewTextBoxColumn { DataPropertyName=..., HeaderText=... }
CellFormatting / CellValidating / DataError / CellValueNeeded
grid.EndEdit(); bindingSource.EndEdit();
```

## Related materials

- [06 · Data binding](../06-data-binding/expert.en.md)

## Sources

- [DataGridView class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview)
- [Performance best practices](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/best-practices-for-scaling-the-windows-forms-datagridview-control)

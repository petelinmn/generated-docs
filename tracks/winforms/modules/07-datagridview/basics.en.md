---
title: "DataGridView: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 07-datagridview
part: 2
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DataGridView: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Data binding](../06-data-binding/basics.en.md) · **Time:** ~1 h

## What this module is about

The **OrderDesk** operator needs an order table like a spreadsheet: columns, highlighted large totals, editing right in a cell. The list from [module 04](../04-lists-and-input/basics.en.md) does not edit cells. After this module you can configure grid columns, bind the grid to objects and know when an edit reaches the data.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## The big picture

A grid consists of **columns** (what to show and how) and **rows** (one per object). A cell at the crossing holds a value and shows it formatted. While editing, an ordinary input control — the **editing control** — appears over the cell.

```mermaid
flowchart LR
    O["Order.Total = 120.5"] --> V["Value"] --> F["FormattedValue: 120.50"]
    E["editing control"] -->|EndEdit| V
    V --> O
```

## An order grid

`MainForm.cs`:

```csharp
using System.ComponentModel;
using System.Globalization;

namespace OrderDesk;

public class Order
{
    public int Id { get; set; }
    public string Customer { get; set; } = "";
    public decimal Total { get; set; }
    public bool Paid { get; set; }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(420, 160);
        var orders = new BindingList<Order>
        {
            new() { Id = 1, Customer = "Anna", Total = 120.5m, Paid = true },
            new() { Id = 2, Customer = "Boris", Total = 2500m }
        };
        var grid = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false, AllowUserToAddRows = false, DataSource = orders };
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order.Id), HeaderText = "No", ReadOnly = true, Width = 50 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order.Customer), HeaderText = "Customer" });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Order.Total),
            HeaderText = "Total",
            DefaultCellStyle = new() { Format = "0.00", FormatProvider = CultureInfo.InvariantCulture, Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(Order.Paid), HeaderText = "Paid" });
        grid.CellFormatting += (_, e) =>
        {
            if (grid.Rows[e.RowIndex].DataBoundItem is Order { Total: > 1000 })
                e.CellStyle!.BackColor = Color.LightYellow;
        };
        Controls.Add(grid);

        Shown += (_, _) =>
        {
            foreach (DataGridViewRow row in grid.Rows)
                Console.WriteLine(string.Join(" | ", row.Cells.Cast<DataGridViewCell>().Select(c => c.FormattedValue)));

            grid.CurrentCell = grid[1, 1];
            grid.BeginEdit(true);
            grid.EditingControl!.Text = "Bella";
            Console.WriteLine($"editing: {grid.IsCurrentCellInEditMode}, model={orders[1].Customer}");
            grid.EndEdit();
            Console.WriteLine($"after EndEdit: model={orders[1].Customer}");
        };
    }
}
```

```text
1 | Anna | 120.50 | True
2 | Boris | 2500.00 | False
editing: True, model=Boris
after EndEdit: model=Bella
```

- `AutoGenerateColumns = false` — only the declared columns. Otherwise the grid adds columns for all other properties.
- `DataPropertyName` names the object property. A check box column is used for `bool`.
- `DefaultCellStyle.Format` changes only the look: `Value` remains a `decimal`.
- `CellFormatting` runs when a cell is painted; here it highlights totals above 1000. `DataBoundItem` returns the row's object.
- While a cell is being edited the object holds the old value. `EndEdit` wrote the new one.
- `AllowUserToAddRows = false` removes the empty row for adding.

## Column types

| Column | For |
|---|---|
| `DataGridViewTextBoxColumn` | text and numbers |
| `DataGridViewCheckBoxColumn` | yes or no |
| `DataGridViewComboBoxColumn` | a choice from a list |
| `DataGridViewButtonColumn` | an action on a row |
| `DataGridViewLinkColumn` | a link |
| `DataGridViewImageColumn` | a picture |

## When to use

| Control | Fits | Does not fit |
|---|---|---|
| `DataGridView` | editing tables, binding to objects | complex row layouts, cards |
| `ListView` | viewing, icons, groups | cell editing |
| a one-record form | a record with many fields | comparing dozens of records |

## Try it yourself

<details><summary>Remove <code>AutoGenerateColumns = false</code>. How many columns appear?</summary>

The same four: no second column is created for a property that already has one with that <code>DataPropertyName</code>. Extra columns would appear for properties without their own.

</details>

<details><summary>Change the first order's total to 1500 in code and call <code>grid.Refresh()</code>. What is highlighted?</summary>

Both rows: <code>CellFormatting</code> runs again on repaint.

</details>

## Beginner mistakes

- ❌ Filling with `Rows.Add` when you have objects → ✅ bind the list.
- ❌ Formatting by writing a string into `Value` → ✅ `Format` or `CellFormatting`.
- ❌ Reading the object while a cell is being edited → ✅ `EndEdit` first.

## Summary

- Columns describe the look and the object property.
- Formatting does not change data.
- An edit is written after editing ends.
- The row object is `Rows[i].DataBoundItem`.

**Next:** an operator can type a negative quantity or letters for a number. How to prevent that across a form — [08 · Validation](../08-validation/basics.en.md).

## Related materials

- [06 · Data binding](../06-data-binding/basics.en.md)

## Sources

- [DataGridView control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/datagridview-control-overview-windows-forms)
- [DataGridView.CellFormatting](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.cellformatting)

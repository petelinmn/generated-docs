---
title: "DataGridView: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 07-datagridview
part: 2
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DataGridView: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Cell validation and input errors

`CellValidating` fires when the user leaves the cell being edited: `e.Cancel = true` keeps them there. `DataError` receives conversion errors, such as letters in a numeric column; with no handler the grid shows its own exception box.

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class Line
{
    public string Product { get; set; } = "";
    public int Quantity { get; set; } = 1;
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 140);
        var lines = new BindingList<Line> { new() { Product = "Book", Quantity = 2 } };
        var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = lines, AllowUserToAddRows = false };
        Controls.Add(grid);

        grid.CellValidating += (_, e) =>
        {
            if (grid.Columns[e.ColumnIndex].DataPropertyName != nameof(Line.Quantity) || !grid.IsCurrentCellInEditMode) return;
            if (int.TryParse((string)e.FormattedValue!, out var n) && n <= 0)
            {
                grid.Rows[e.RowIndex].ErrorText = "Quantity must be positive";
                e.Cancel = true;
                Console.WriteLine($"  rejected: {n}");
            }
        };
        grid.CellEndEdit += (_, e) => grid.Rows[e.RowIndex].ErrorText = "";
        grid.DataError += (_, e) =>
        {
            Console.WriteLine($"  DataError: {e.Exception!.GetType().Name}");
            e.Cancel = true;
        };

        Shown += (_, _) =>
        {
            Console.WriteLine($"columns: {string.Join(", ", grid.Columns.Cast<DataGridViewColumn>().Select(c => c.Name))}");
            foreach (var input in new[] { "-1", "abc", "5" })
            {
                grid.CurrentCell = grid[1, 0];
                grid.BeginEdit(true);
                grid.EditingControl!.Text = input;
                try { grid.CurrentCell = grid[0, 0]; }
                catch (Exception e) { Console.WriteLine($"  {e.GetType().Name}"); }
                var ended = !grid.IsCurrentCellInEditMode;
                Console.WriteLine($"input={input,-4} ended={ended} model={lines[0].Quantity}");
                if (!ended) grid.CancelEdit();
            }
        };
    }
}
```

```text
columns: Product, Quantity
  rejected: -1
  InvalidOperationException
input=-1   ended=False model=2
  DataError: FormatException
  InvalidOperationException
input=abc  ended=False model=2
input=5    ended=True model=5
```

- `-1` was rejected by validation. Moving `CurrentCell` from code then throws `InvalidOperationException`.
- `abc` does not convert to `int` — that is a `DataError`, the model did not change.
- `5` passed and the model was updated.
- `EndEdit()` by itself does not raise `CellValidating`: validation is tied to leaving the cell.

## Sorting

A header click sorts a bound grid only if the source can sort. `BindingList<T>` cannot.

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class Order
{
    public string Customer { get; set; } = "";
    public decimal Total { get; set; }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var orders = new BindingList<Order> { new() { Customer = "B", Total = 5 }, new() { Customer = "A", Total = 9 } };
        var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = orders, AllowUserToAddRows = false };
        Controls.Add(grid);

        Shown += (_, _) =>
        {
            try
            {
                grid.Sort(grid.Columns["Customer"]!, ListSortDirection.Ascending);
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Sort over BindingList<T>: InvalidOperationException");
            }
            grid.DataSource = new BindingList<Order>([.. orders.OrderBy(o => o.Customer)]);
            Console.WriteLine($"first after reassign: {grid[0, 0].Value}");
        };
    }
}
```

```text
Sort over BindingList<T>: InvalidOperationException
first after reassign: A
```

Options: assign a sorted list on `ColumnHeaderMouseClick`, bind to a `DataTable`, or write a `BindingList<T>` subclass that supports sorting.

## Virtual mode

With hundreds of thousands of rows data is not copied into the grid: set `RowCount` and supply values on demand in `CellValueNeeded`. For editing there is `CellValuePushed`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 300);
        var requests = 0;
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            VirtualMode = true,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false
        };
        grid.Columns.Add("no", "No");
        grid.Columns.Add("name", "Customer");
        grid.CellValueNeeded += (_, e) =>
        {
            requests++;
            e.Value = e.ColumnIndex == 0 ? e.RowIndex + 1 : $"customer {e.RowIndex + 1}";
        };
        Controls.Add(grid);

        Shown += (_, _) =>
        {
            grid.RowCount = 1_000_000;
            grid.Refresh();
            Console.WriteLine($"rows: {grid.RowCount}");
            Console.WriteLine($"displayed: under 30 = {grid.DisplayedRowCount(true) < 30}");
            Console.WriteLine($"values requested: under 500 = {requests < 500}");
            grid.FirstDisplayedScrollingRowIndex = 500_000;
            grid.Refresh();
            Console.WriteLine($"cell: {grid[1, 500_000].Value}");
        };
    }
}
```

```text
rows: 1000000
displayed: under 30 = True
values requested: under 500 = True
cell: customer 500001
```

Values were requested for visible cells only. In this mode you add columns by hand and set no `DataSource`.

## Best practices

- Declare columns explicitly.
- Keep `CellFormatting` fast: it is called often.
- Call `EndEdit` on the grid and the `BindingSource` before saving.
- `AutoSizeColumnsMode = Fill` instead of hand fitting; do not enable `AutoSizeRowsMode` on big grids.

## Common mistakes

- ❌ No `DataError` handler.
- ❌ Creating a new `Font` or `Brush` on every `CellFormatting` call.
- ❌ Expecting `EndEdit` to validate.

## Comparison with other tracks

The WPF `DataGrid` declares columns in XAML, virtualizes rows by default and sorts through a `CollectionView`. In WinForms virtual mode and object sorting are done by hand.

## Related materials

- [16 · Performance and resources](../16-performance-and-resources/basics.en.md)

## Sources

- [DataGridView.DataError](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.dataerror)
- [Virtual mode](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/virtual-mode-in-the-windows-forms-datagridview-control)

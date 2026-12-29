---
title: "Упражнения: DataGridView"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 07-datagridview
part: 2
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: DataGridView

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Таблица заказов

**Задача:** четыре колонки, формат суммы, подсветка крупных заказов, правка имени.

**Ожидаемый результат:**

```text
1 | Anna | 120.50 | True
2 | Boris | 2500.00 | False
editing: True, model=Boris
after EndEdit: model=Bella
```

<details><summary>Подсказка</summary>

`AutoGenerateColumns`, `CellFormatting`, `EndEdit`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Проверка количества

**Задача:** не принимать неположительное количество и буквы.

**Ожидаемый результат:**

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

<details><summary>Подсказка</summary>

`CellValidating`, `DataError`, `CancelEdit`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Миллион строк

**Задача:** показать миллион заказов в виртуальном режиме.

**Ожидаемый результат:**

```text
rows: 1000000
displayed: under 30 = True
values requested: under 500 = True
cell: customer 500001
```

<details><summary>Подсказка</summary>

`VirtualMode`, `RowCount`, `CellValueNeeded`.

</details>

<details><summary>Решение</summary>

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

</details>

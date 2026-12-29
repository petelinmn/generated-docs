---
title: "DataGridView: продвинутая теория"
lang: ru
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

# DataGridView: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Проверка ячеек и ошибки ввода

`CellValidating` срабатывает, когда пользователь покидает редактируемую ячейку: `e.Cancel = true` не даёт уйти. `DataError` получает ошибки преобразования, например буквы в числовой колонке; без обработчика таблица покажет своё окно с исключением.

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

- `-1` отклонено проверкой. Попытка увести `CurrentCell` из кода при этом бросает `InvalidOperationException`.
- `abc` не преобразуется в `int` — это `DataError`, модель не изменилась.
- `5` прошло, модель обновилась.
- `EndEdit()` сам по себе `CellValidating` не вызывает: проверка привязана к уходу из ячейки.

## Сортировка

Щелчок по заголовку сортирует привязанную таблицу, только если источник это умеет. `BindingList<T>` не умеет.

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

Варианты: переприсвоить отсортированный список по событию `ColumnHeaderMouseClick`, привязаться к `DataTable` или реализовать наследника `BindingList<T>` с поддержкой сортировки.

## Виртуальный режим

При сотнях тысяч строк данные не копируют в таблицу: задают `RowCount`, а значения отдают по запросу `CellValueNeeded`. Для редактирования есть `CellValuePushed`.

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

Значения запрошены только для видимых ячеек. Колонки в этом режиме добавляют вручную, `DataSource` не задают.

## Лучшие практики

- Колонки описывать явно.
- `CellFormatting` держать быстрым: он вызывается часто.
- Перед сохранением вызывать `EndEdit` у таблицы и `BindingSource`.
- `AutoSizeColumnsMode = Fill` вместо ручной подгонки; `AutoSizeRowsMode` на больших таблицах не включать.

## Частые ошибки

- ❌ Нет обработчика `DataError`.
- ❌ Создавать новый `Font` или `Brush` в `CellFormatting` на каждый вызов.
- ❌ Ждать проверки от `EndEdit`.

## Сравнение с другими треками

WPF `DataGrid` описывает колонки в XAML, виртуализует строки по умолчанию и сортирует через `CollectionView`. В WinForms виртуальный режим и сортировку объектов делают вручную.

## Связанные материалы

- [16 · Производительность и ресурсы](../16-performance-and-resources/basics.ru.md)

## Источники

- [DataGridView.DataError](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.dataerror)
- [Virtual mode](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/virtual-mode-in-the-windows-forms-datagridview-control)

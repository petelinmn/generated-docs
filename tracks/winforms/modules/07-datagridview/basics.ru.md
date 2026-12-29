---
title: "DataGridView: базовая теория"
lang: ru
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

# DataGridView: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Привязка данных](../06-data-binding/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оператору **OrderDesk** нужна таблица заказов, как в электронных таблицах: колонки, выделение крупных сумм, правка прямо в ячейке. Список из [модуля 04](../04-lists-and-input/basics.ru.md) ячейки не редактирует. После модуля можно настроить колонки таблицы, привязать её к объектам и понять, в какой момент правка попадает в данные.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Общая картина

Таблица состоит из **колонок** (что и как показывать) и **строк** (по одной на объект). Ячейка на пересечении хранит значение и показывает его в отформатированном виде. При редактировании поверх ячейки появляется обычный элемент ввода — **редактирующий элемент**.

```mermaid
flowchart LR
    O["Order.Total = 120.5"] --> V["Value"] --> F["FormattedValue: 120.50"]
    E["editing control"] -->|EndEdit| V
    V --> O
```

## Таблица заказов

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

- `AutoGenerateColumns = false` — колонки только те, что описаны. Иначе таблица добавит колонки для всех остальных свойств.
- `DataPropertyName` называет свойство объекта. Для `bool` взята колонка с флажком.
- `DefaultCellStyle.Format` меняет только вид: в `Value` остаётся `decimal`.
- `CellFormatting` вызывается при отрисовке ячейки; здесь он подсвечивает строки с суммой больше 1000. `DataBoundItem` возвращает объект строки.
- Пока ячейка редактируется, в объекте старое значение. `EndEdit` записал новое.
- `AllowUserToAddRows = false` убирает пустую строку для добавления.

## Типы колонок

| Колонка | Для чего |
|---|---|
| `DataGridViewTextBoxColumn` | текст и числа |
| `DataGridViewCheckBoxColumn` | да или нет |
| `DataGridViewComboBoxColumn` | выбор из списка |
| `DataGridViewButtonColumn` | действие над строкой |
| `DataGridViewLinkColumn` | ссылка |
| `DataGridViewImageColumn` | картинка |

## Когда использовать

| Элемент | Подходит | Не подходит |
|---|---|---|
| `DataGridView` | редактирование таблиц, привязка к объектам | сложная вёрстка строк, карточки |
| `ListView` | просмотр, значки, группы | редактирование ячеек |
| форма по одной записи | много полей у записи | сравнение десятков записей |

## Попробуйте сами

<details><summary>Убрать <code>AutoGenerateColumns = false</code>. Сколько станет колонок?</summary>

Те же четыре: для свойства, у которого уже есть колонка с таким <code>DataPropertyName</code>, вторая не создаётся. Лишние колонки появились бы у свойств без своей колонки.

</details>

<details><summary>Изменить сумму первого заказа на 1500 в коде и вызвать <code>grid.Refresh()</code>. Что подсветится?</summary>

Обе строки: <code>CellFormatting</code> вызывается заново при перерисовке.

</details>

## Ошибки новичка

- ❌ Заполнять `Rows.Add` вручную при наличии объектов → ✅ привязать список.
- ❌ Форматировать, записывая строку в `Value` → ✅ `Format` или `CellFormatting`.
- ❌ Читать объект, пока ячейка редактируется → ✅ сначала `EndEdit`.

## Итоги

- Колонки описывают вид и свойство объекта.
- Форматирование не меняет данные.
- Правка записывается после завершения редактирования.
- Объект строки — `Rows[i].DataBoundItem`.

**Дальше:** оператор может ввести отрицательное количество или буквы вместо числа. Как этого не допустить на всей форме — [08 · Проверка ввода](../08-validation/basics.ru.md).

## Связанные материалы

- [06 · Привязка данных](../06-data-binding/basics.ru.md)

## Источники

- [DataGridView control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/datagridview-control-overview-windows-forms)
- [DataGridView.CellFormatting](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.cellformatting)

---
title: "Привязка данных: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Списки и ввод](../04-lists-and-input/basics.ru.md), [C#: события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Карточка заказа в **OrderDesk** — это объект `Order` и несколько полей. Без помощи пришлось бы копировать значения в поля при выборе строки и обратно при изменении. После модуля это делает привязка: выбрал строку — поля заполнились, изменил поле — изменился объект.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Общая картина

**Привязка данных** — правило «это свойство элемента показывает то свойство объекта». Между формой и списком объектов ставят `BindingSource`: он помнит, какая строка сейчас текущая, и все привязанные элементы смотрят на неё.

```mermaid
flowchart LR
    L["BindingList of Order"] <--> S["BindingSource (Current)"]
    S <--> LB["ListBox: DataSource"]
    S <--> TB["TextBox: Text = Customer"]
    S <--> NU["NumericUpDown: Value = Quantity"]
```

Как закладка в книге заказов: все смотрят на страницу, где она лежит.

## Уведомления об изменениях

Привязка узнаёт об изменении только от самих данных. Объект сообщает о смене свойства событием `PropertyChanged` из интерфейса `INotifyPropertyChanged`, список о добавлении и удалении — через `BindingList<T>`.

`MainForm.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class Order : INotifyPropertyChanged
{
    private string _customer = "";
    private int _quantity;

    public string Customer
    {
        get => _customer;
        set => Set(ref _customer, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => Set(ref _quantity, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 210);

        var orders = new BindingList<Order>
        {
            new() { Customer = "Anna", Quantity = 2 },
            new() { Customer = "Boris", Quantity = 1 }
        };
        var source = new BindingSource { DataSource = orders };

        var list = new ListBox { Location = new Point(12, 12), Size = new Size(296, 100), DataSource = source, DisplayMember = "Customer" };
        var customer = new TextBox { Location = new Point(12, 124), Width = 200 };
        var quantity = new NumericUpDown { Location = new Point(12, 156), Width = 80 };
        customer.DataBindings.Add("Text", source, "Customer", true, DataSourceUpdateMode.OnPropertyChanged);
        quantity.DataBindings.Add("Value", source, "Quantity", true, DataSourceUpdateMode.OnPropertyChanged);
        Controls.AddRange(list, customer, quantity);

        Shown += (_, _) =>
        {
            Report("start");
            source.Position = 1;
            Report("next row");
            customer.Text = "Bella";
            Report("typed");
            orders[1].Quantity = 5;
            Report("model changed");
            orders.Add(new Order { Customer = "Clara", Quantity = 3 });
            Console.WriteLine($"rows in list: {list.Items.Count}");

            void Report(string step) => Console.WriteLine(
                $"{step,-14} box={customer.Text}/{quantity.Value} model={((Order)source.Current!).Customer}/{((Order)source.Current!).Quantity} list={list.SelectedIndex}");
        };
    }
}
```

```text
start          box=Anna/2 model=Anna/2 list=0
next row       box=Boris/1 model=Boris/1 list=1
typed          box=Bella/1 model=Bella/1 list=1
model changed  box=Bella/5 model=Bella/5 list=1
rows in list: 3
```

- Смена `Position` перенесла в поля данные второго заказа.
- Ввод в поле изменил объект: режим `OnPropertyChanged` записывает значение сразу. По умолчанию (`OnValidation`) это происходит, когда поле теряет фокус.
- Изменение `orders[1].Quantity` из кода появилось в поле благодаря `PropertyChanged`.
- Добавленный в `BindingList<T>` заказ сразу попал в `ListBox`.

## Что будет без уведомлений

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed class Silent { public string Name { get; set; } = "old"; }

    public MainForm()
    {
        Text = "Order desk";

        var silent = new Silent();
        var box = new TextBox { Location = new Point(12, 12) };
        var plain = new List<Silent> { silent };
        var list = new ListBox { Location = new Point(12, 44), DisplayMember = "Name", DataSource = plain };
        box.DataBindings.Add("Text", silent, "Name");
        Controls.AddRange(box, list);

        Shown += (_, _) =>
        {
            silent.Name = "new";
            Console.WriteLine($"no INotifyPropertyChanged: box={box.Text}");
            plain.Add(new Silent());
            Console.WriteLine($"List<T>: items in list={list.Items.Count}, in data={plain.Count}");

            var bound = new BindingList<Silent>();
            var other = new ListBox { Location = new Point(150, 44), DisplayMember = "Name", DataSource = bound };
            Controls.Add(other);
            bound.Add(new Silent());
            Console.WriteLine($"BindingList<T>: items in list={other.Items.Count}");

            var wrong = new TextBox();
            Controls.Add(wrong);
            try
            {
                wrong.DataBindings.Add("Text", silent, "Nmae");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"typo in member: {e.GetType().Name}");
            }
        };
    }
}
```

```text
no INotifyPropertyChanged: box=old
List<T>: items in list=1, in data=2
BindingList<T>: items in list=1
typo in member: ArgumentException
```

- Объект без `INotifyPropertyChanged` изменился, а поле показывает старое значение.
- `List<T>` не сообщает о добавлении: в данных две строки, на экране одна.
- Опечатка в имени члена обнаруживается только при запуске — пишите `nameof(...)`.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| привязка | редактирование объектов, списки, таблицы | разовый вывод, сложная логика отображения |
| ручное копирование | диалог с двумя полями | много полей и смена текущей записи |

## Попробуйте сами

<details><summary>Убрать <code>DataSourceUpdateMode.OnPropertyChanged</code>. Что будет в модели после строки «typed»?</summary>

Старое имя: запись произойдёт, когда поле пройдёт проверку при уходе фокуса.

</details>

<details><summary>Заменить <code>BindingList</code> на <code>List</code> в первом примере. Что изменится?</summary>

После <code>orders.Add</code> в <code>ListBox</code> останется две строки.

</details>

## Ошибки новичка

- ❌ `List<T>` как источник изменяемого списка → ✅ `BindingList<T>`.
- ❌ Свойства без уведомлений → ✅ `INotifyPropertyChanged`.
- ❌ Привязывать элементы к разным источникам → ✅ к одному `BindingSource`.

## Итоги

- Привязка переносит значения между элементом и объектом.
- `BindingSource` задаёт текущую строку.
- Об изменениях сообщают `INotifyPropertyChanged` и `BindingList<T>`.
- `DataSourceUpdateMode` решает, когда значение попадёт в объект.

**Дальше:** список с одной колонкой мало. Таблица с редактированием — [07 · DataGridView](../07-datagridview/basics.ru.md).

## Связанные материалы

- [WPF: привязка данных](../../../wpf/modules/05-data-binding/basics.ru.md)

## Источники

- [Data binding overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/data/overview)
- [BindingSource](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingsource)
- [INotifyPropertyChanged](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged)

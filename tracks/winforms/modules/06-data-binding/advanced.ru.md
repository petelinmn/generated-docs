---
title: "Привязка данных: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Формат и разбор значений

Событие `Format` превращает значение объекта в то, что видит пользователь, `Parse` — обратно. Ошибки преобразования сообщает `BindingComplete`.

`MainForm.cs`:

```csharp
using System.ComponentModel;
using System.Globalization;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed class Price : INotifyPropertyChanged
    {
        private decimal _value = 10m;
        public decimal Value
        {
            get => _value;
            set { _value = value; PropertyChanged?.Invoke(this, new(nameof(Value))); }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public MainForm()
    {
        Text = "Order desk";
        var price = new Price();
        var box = new TextBox { Location = new Point(12, 12) };
        Controls.Add(box);

        var binding = new Binding("Text", price, nameof(Price.Value), true, DataSourceUpdateMode.OnPropertyChanged);
        binding.Format += (_, e) => e.Value = ((decimal)e.Value!).ToString("0.00", CultureInfo.InvariantCulture) + " RUB";
        binding.Parse += (_, e) =>
        {
            var text = ((string)e.Value!).Replace("RUB", "").Trim();
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                e.Value = number;
        };
        binding.BindingComplete += (_, e) =>
        {
            if (e.BindingCompleteState != BindingCompleteState.Success)
                Console.WriteLine($"  binding error: {e.BindingCompleteState}");
        };
        box.DataBindings.Add(binding);

        Shown += (_, _) =>
        {
            Console.WriteLine($"box={box.Text}");
            box.Text = "25.5";
            binding.WriteValue();
            Console.WriteLine($"model={price.Value.ToString(CultureInfo.InvariantCulture)} box={box.Text}");
            box.Text = "abc";
            binding.WriteValue();
            Console.WriteLine($"model={price.Value.ToString(CultureInfo.InvariantCulture)} box={box.Text}");
            // Without this the unparsed text keeps the form from closing.
            binding.ReadValue();
            Console.WriteLine($"after ReadValue: box={box.Text}");
        };
    }
}
```

```text
box=10.00 RUB
model=25.5 box=25.50 RUB
  binding error: Exception
  binding error: Exception
model=25.5 box=abc
after ReadValue: box=25.50 RUB
```

- `25.5` разобрано и записано в модель, поле переформатировано.
- `abc` не разобралось: модель не изменилась, а неверный текст остался.
- Пока значение не проходит проверку, фокус не уходит и форма не закрывается крестиком. Поэтому пример возвращает значение через `ReadValue`; в приложении даётся отмена (Esc) или кнопка с `CausesValidation = false` ([модуль 08](../08-validation/basics.ru.md)).

## Главная и подчинённая таблицы

Второй `BindingSource`, построенный на первом с именем свойства-коллекции, всегда показывает строки текущего объекта.

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class Line
{
    public string Product { get; set; } = "";
}

public class Customer
{
    public string Name { get; set; } = "";
    public BindingList<Line> Lines { get; } = [];
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 150);

        var data = new BindingList<Customer>
        {
            new() { Name = "Anna", Lines = { new() { Product = "Book" }, new() { Product = "Pen" } } },
            new() { Name = "Boris", Lines = { new() { Product = "Game" } } }
        };

        var customers = new BindingSource { DataSource = data };
        var lines = new BindingSource(customers, nameof(Customer.Lines));
        var master = new ListBox { Location = new Point(12, 12), Size = new Size(140, 120), DataSource = customers, DisplayMember = nameof(Customer.Name) };
        var detail = new ListBox { Location = new Point(168, 12), Size = new Size(140, 120), DataSource = lines, DisplayMember = nameof(Line.Product) };
        Controls.AddRange(master, detail);

        customers.CurrentChanged += (_, _) => Console.WriteLine($"current: {((Customer)customers.Current!).Name}");

        Shown += (_, _) =>
        {
            Console.WriteLine($"lines: {Texts(detail)}");
            master.SelectedIndex = 1;
            Console.WriteLine($"lines: {Texts(detail)}");

            var added = (Line)lines.AddNew()!;
            added.Product = "Dice";
            lines.EndEdit();
            lines.ResetCurrentItem();
            Console.WriteLine($"lines: {Texts(detail)}; in model: {data[1].Lines.Count}");

            Console.WriteLine($"filtering: {customers.SupportsFiltering}, sorting: {customers.SupportsSorting}");
        };
    }

    private static string Texts(ListBox list) =>
        string.Join(", ", list.Items.Cast<Line>().Select(l => l.Product));
}
```

```text
lines: Book, Pen
current: Boris
lines: Game
lines: Game, Dice; in model: 2
filtering: False, sorting: False
```

- Смена клиента сменила список строк без кода.
- `AddNew` создал объект и добавил его в модель, `ResetCurrentItem` перечитал его для списка: у `Line` нет уведомлений.
- `BindingList<T>` не умеет ни фильтровать, ни сортировать: `SupportsFiltering` и `SupportsSorting` равны `False`. `Filter` и `Sort` работают у источников вроде `DataView`; для своих объектов переприсваивают отобранный список.

## Лучшие практики

- Один `BindingSource` на один набор данных.
- Имена членов через `nameof`.
- Общий базовый класс с методом `Set` для уведомлений.
- `formattingEnabled: true` в `DataBindings.Add`.

## Частые ошибки

- ❌ Менять `BindingList<T>` из фонового потока.
- ❌ Ждать фильтрации от `BindingSource` над `BindingList<T>`.
- ❌ Не вызывать `EndEdit` перед сохранением.

## Сравнение с другими треками

WPF строит интерфейс вокруг привязки и `DataContext`, с шаблонами и конвертерами. В WinForms привязка проще: свойство к свойству, преобразование — событиями.

## Связанные материалы

- [14 · Архитектура приложения](../14-application-architecture/basics.ru.md)

## Источники

- [Binding.Format](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.binding.format)
- [BindingSource.Filter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingsource.filter)

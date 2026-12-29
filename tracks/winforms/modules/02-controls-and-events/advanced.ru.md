---
title: "Элементы и события: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и события: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Один обработчик на несколько элементов

Обработчик-метод может обслуживать много элементов: кто именно сработал, говорит `sender`, а дополнительные данные удобно держать в `Tag`. Лямбды короче, но захватывают переменные.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 160);
        var buttons = new List<Button>();
        for (var i = 0; i < 3; i++)
        {
            var city = new[] { "Moscow", "Kazan", "Tver" }[i];
            var button = new Button { Text = city, Tag = i + 1, Location = new Point(12, 12 + i * 32) };
            button.Click += (_, _) => Console.WriteLine($"lambda: city={city}, i={i}");
            button.Click += OnCityClick;
            buttons.Add(button);
            Controls.Add(button);
        }

        Shown += (_, _) =>
        {
            buttons[0].PerformClick();
            Console.WriteLine("-- unsubscribed --");
            buttons[0].Click -= OnCityClick;
            buttons[0].PerformClick();
        };
    }

    private void OnCityClick(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        Console.WriteLine($"method: {button.Text}, Tag={button.Tag}");
    }
}
```

```text
lambda: city=Moscow, i=3
method: Moscow, Tag=1
-- unsubscribed --
lambda: city=Moscow, i=3
```

- `i` в лямбде равно `3` у всех кнопок: переменная `for` одна на весь цикл. `city` объявлена внутри тела и своя у каждой итерации.
- Метод `OnCityClick` удалось отписать. Лямбду отписать нечем, если не сохранить делегат в переменную.

## Свои события

Когда несколько элементов образуют один блок, наружу отдают не щелчок по кнопке, а событие со смыслом предметной области.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class OrderAddedEventArgs(string customer) : EventArgs
{
    public string Customer { get; } = customer;
}

public class OrderInput : FlowLayoutPanel
{
    private readonly TextBox _name = new() { Width = 160 };
    private readonly Button _add = new() { Text = "Add" };

    public event EventHandler<OrderAddedEventArgs>? OrderAdded;

    public OrderInput()
    {
        AutoSize = true;
        Controls.AddRange(_name, _add);
        _add.Click += (_, _) => OrderAdded?.Invoke(this, new OrderAddedEventArgs(_name.Text));
    }

    public void Enter(string customer)
    {
        _name.Text = customer;
        _add.PerformClick();
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var input = new OrderInput();
        input.OrderAdded += (_, e) => Console.WriteLine($"added: {e.Customer}");
        Controls.Add(input);
        Shown += (_, _) => input.Enter("Anna");
    }
}
```

```text
added: Anna
```

Форма не знает, из чего состоит `OrderInput`: его можно переделать, не трогая форму. Для элементов с дизайнером то же делает `UserControl` ([модуль 11](../11-custom-controls/basics.ru.md)).

## Клавиатура

Нажатие клавиши даёт `KeyDown`, затем `KeyPress` (только для символов), затем `KeyUp`. С `KeyPreview = true` форма получает события раньше элемента с фокусом.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new TextBox { Location = new Point(12, 12) };
        Controls.Add(box);

        KeyPreview = true;
        KeyDown += (_, e) => Console.WriteLine($"form KeyDown: {e.KeyCode}");
        box.KeyDown += (_, e) => Console.WriteLine($"box KeyDown:  {e.KeyCode}");
        box.KeyPress += (_, e) =>
        {
            e.Handled = !char.IsAsciiDigit(e.KeyChar);
            Console.WriteLine($"box KeyPress: '{e.KeyChar}' handled={e.Handled}");
        };

        Shown += async (_, _) =>
        {
            Activate();
            box.Focus();
            SendKeys.SendWait("a7");
            await Task.Delay(300);
            Console.WriteLine($"text: {box.Text}");
        };
    }
}
```

```text
form KeyDown: A
box KeyDown:  A
box KeyPress: 'a' handled=True
form KeyDown: D7
box KeyDown:  D7
box KeyPress: '7' handled=False
text: 7
```

`SendKeys` здесь заменяет пользователя. `e.Handled = true` в `KeyPress` не пустил букву в поле. Это не защищает от вставки из буфера: значение всё равно проверяют ([модуль 08](../08-validation/basics.ru.md)).

## Освобождение элементов

Элемент держит ресурсы Windows и освобождается методом `Dispose`. Форма освобождает всё, что лежит в её `Controls`, но не то, что из коллекции убрали.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var panel = new Panel { Dock = DockStyle.Fill };
        var removed = new Button { Text = "Removed" };
        var kept = new Button { Text = "Kept" };
        panel.Controls.Add(removed);
        panel.Controls.Add(kept);
        Controls.Add(panel);

        Shown += (_, _) =>
        {
            panel.Controls.Remove(removed);
            Console.WriteLine($"after Remove: parent={removed.Parent?.GetType().Name ?? "null"}, disposed={removed.IsDisposed}");
            Close();
        };
        FormClosed += (_, _) => Console.WriteLine($"FormClosed:   kept disposed={kept.IsDisposed}");
        Disposed += (_, _) => Console.WriteLine($"form Disposed: kept={kept.IsDisposed}, removed={removed.IsDisposed}");
    }
}
```

```text
after Remove: parent=null, disposed=False
FormClosed:   kept disposed=False
form Disposed: kept=True, removed=False
```

Убранная кнопка осталась неосвобождённой — это утечка дескрипторов, если так делать многократно. Динамически удаляемые элементы освобождают явно: `removed.Dispose()`.

## Лучшие практики

- Обработчик — тонкий: прочитал ввод, вызвал метод с логикой, показал результат.
- Имена обработчиков по смыслу: `saveButton_Click` или `OnSaveClick`.
- `async void` — только в обработчиках, внутри `try/catch`.

## Частые ошибки

- ❌ Переменная `for` в лямбде.
- ❌ `Controls.Clear()` без освобождения элементов.
- ❌ Вызов обработчика руками (`saveButton_Click(null, null!)`) вместо общего метода.

## Сравнение с другими треками

В [WPF](../../../wpf/modules/08-routed-events-and-input/basics.ru.md) события проходят по дереву элементов, в WinForms событие получает только тот элемент, у которого оно случилось.

## Связанные материалы

- [01 · Первое приложение](../01-first-app/expert.ru.md)

## Источники

- [Keyboard events](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/input-keyboard/events)
- [Control.Dispose](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.dispose)

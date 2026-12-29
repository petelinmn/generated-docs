---
title: "Упражнения: Первое приложение"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Первое приложение

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Окно OrderDesk

**Задача:** форма 420×160 с заголовком и надписью «No orders yet»; после показа напечатайте число элементов.

**Ожидаемый результат:**

```text
controls: 1 (Label)
```

<details><summary>Подсказка</summary>

`ClientSize`, `Controls.Add`, `Shown`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(420, 160);

        var label = new Label { Text = "No orders yet", AutoSize = true, Location = new Point(12, 12) };
        Controls.Add(label);

        Shown += (_, _) =>
        {
            Console.WriteLine($"title:    {Text}");
            Console.WriteLine($"controls: {Controls.Count} ({Controls[0].GetType().Name})");
            Console.WriteLine($"thread:   {Thread.CurrentThread.GetApartmentState()}, message loop: {Application.MessageLoop}");
        };
    }
}
```

</details>

## 2. 🟡 Несохранённые данные

**Задача:** первая попытка закрытия отменяется, вторая проходит.

**Ожидаемый результат:**

```text
after first Close: visible=True
```

<details><summary>Подсказка</summary>

`OnFormClosing`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private bool _unsaved = true;

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Close();
            Console.WriteLine($"after first Close: visible={Visible}");
            _unsaved = false;
            Close();
        };
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        e.Cancel = _unsaved;
        Console.WriteLine($"OnFormClosing: reason={e.CloseReason}, cancel={e.Cancel}");
    }
}
```

</details>

## 3. 🔴 Два окна

**Задача:** приложение с двумя окнами, завершающееся после закрытия последнего.

**Ожидаемый результат:**

```text
last window closed, leaving the message loop
```

<details><summary>Подсказка</summary>

`ApplicationContext`, `ExitThread`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm(string title)
    {
        Text = title;
        Shown += (_, _) => Close();
        FormClosed += (_, _) => Console.WriteLine($"{Text} closed");
    }
}

public class DeskContext : ApplicationContext
{
    private int _open;

    public DeskContext()
    {
        foreach (var title in new[] { "Orders", "Customers" })
        {
            var form = new MainForm(title);
            form.FormClosed += (_, _) =>
            {
                if (--_open == 0)
                {
                    Console.WriteLine("last window closed, leaving the message loop");
                    ExitThread();
                }
            };
            _open++;
            form.Show();
        }
    }
}
```

</details>

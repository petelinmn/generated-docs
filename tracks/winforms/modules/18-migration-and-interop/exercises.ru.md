---
title: "Упражнения: Миграция и интероп"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Миграция и интероп

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Своё сообщение

**Задача:** зарегистрируйте сообщение, пошлите его себе и обработайте.

**Ожидаемый результат:**

```text
registered message id in range: True
title length from Win32: 10
posted: True
after PostMessage
WndProc: new order 42
```

<details><summary>Подсказка</summary>

`RegisterWindowMessage`, `PostMessage`, `WndProc`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Runtime.InteropServices;

namespace OrderDesk;

public partial class MainForm : Form
{
    [LibraryImport("user32.dll", EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessage(string name);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll")]
    private static partial int GetWindowTextLengthW(IntPtr window);

    private readonly uint _newOrder = RegisterWindowMessage("OrderDesk.NewOrder");

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Console.WriteLine($"registered message id in range: {_newOrder is >= 0xC000 and <= 0xFFFF}");
            Console.WriteLine($"title length from Win32: {GetWindowTextLengthW(Handle)}");
            Console.WriteLine($"posted: {PostMessage(Handle, _newOrder, 42, 0)}");
            Console.WriteLine("after PostMessage");
        };
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == (int)_newOrder)
        {
            Console.WriteLine($"WndProc: new order {m.WParam}");
            return;
        }
        base.WndProc(ref m);
    }
}
```

</details>

## 2. 🟡 Ползунок WPF

**Задача:** вставьте ползунок WPF в форму и свяжите с надписью.

**Ожидаемый результат:**

```text
Discount: 15%
host is a WinForms control: True
```

<details><summary>Подсказка</summary>

`UseWPF`, `ElementHost`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows.Forms.Integration;
using Wpf = System.Windows.Controls;

namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var slider = new Wpf.Slider { Minimum = 0, Maximum = 100 };
        var host = new ElementHost { Dock = DockStyle.Top, Height = 40, Child = slider };
        var label = new Label { Dock = DockStyle.Top };
        Controls.Add(label);
        Controls.Add(host);

        slider.ValueChanged += (_, e) => label.Text = $"Discount: {e.NewValue:0}%";

        Shown += (_, _) =>
        {
            slider.Value = 15;
            Console.WriteLine(label.Text);
            Console.WriteLine($"host is a WinForms control: {host is Control}");
        };
    }
}
```

</details>

## 3. 🔴 Типизированный обмен

**Задача:** передайте свой тип через `DataObject` без `BinaryFormatter`.

**Ожидаемый результат:**

```text
has format: True
read back: True, Order { Id = 42, Customer = Anna }
```

<details><summary>Подсказка</summary>

`SetDataAsJson`, `TryGetData`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Text.Json;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed record Order(int Id, string Customer);

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            var data = new DataObject();
            data.SetDataAsJson("OrderDesk.Order", new Order(42, "Anna"));
            Console.WriteLine($"has format: {data.GetDataPresent("OrderDesk.Order")}");
            var found = data.TryGetData<Order>("OrderDesk.Order", out var order);
            Console.WriteLine($"read back: {found}, {order}");
        };
    }
}
```

</details>

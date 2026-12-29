---
title: "Упражнения: Производительность и ресурсы"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Производительность и ресурсы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Найдите утечку

**Задача:** покажите, что подписанная на статическое событие форма не собирается, и исправьте.

**Ожидаемый результат:**

```text
not unsubscribed: alive=True
unsubscribed: alive=False
handlers still running in closed forms: 1
```

<details><summary>Подсказка</summary>

`WeakReference`, `FormClosed`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Runtime.CompilerServices;

namespace OrderDesk;

public static class Prices
{
    public static event EventHandler? Changed;
    public static void Raise() => Changed?.Invoke(null, EventArgs.Empty);
}

public sealed class CardForm : Form
{
    public static int Handled;

    public CardForm(bool unsubscribe)
    {
        ShowInTaskbar = false;
        Prices.Changed += OnPricesChanged;
        if (unsubscribe)
            FormClosed += (_, _) => Prices.Changed -= OnPricesChanged;
    }

    private void OnPricesChanged(object? sender, EventArgs e) => Handled++;
}

public class MainForm : Form
{
    // A separate method, so no local variable keeps the form alive.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(bool unsubscribe)
    {
        var card = new CardForm(unsubscribe);
        card.Show();
        card.Close();
        return new WeakReference(card);
    }

    public MainForm()
    {
        Text = "Order desk";
        Shown += async (_, _) =>
        {
            var leaked = OpenAndClose(unsubscribe: false);
            var clean = OpenAndClose(unsubscribe: true);
            await Task.Delay(200);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Console.WriteLine($"not unsubscribed: alive={leaked.IsAlive}");
            Console.WriteLine($"unsubscribed: alive={clean.IsAlive}");
            Prices.Raise();
            Console.WriteLine($"handlers still running in closed forms: {CardForm.Handled}");
        };
    }
}
```

</details>

## 2. 🟡 Массовое добавление

**Задача:** сравните число проходов компоновки и объекты USER.

**Ожидаемый результат:**

```text
layout passes without SuspendLayout: 400
after Remove: USER objects freed = False
layout passes with SuspendLayout: 2
after Dispose: USER objects freed = True
items: 10000
```

<details><summary>Подсказка</summary>

`SuspendLayout`, `Dispose`, `GetGuiResources`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Runtime.InteropServices;

namespace OrderDesk;

public class MainForm : Form
{
    [DllImport("user32.dll")]
    private static extern int GetGuiResources(IntPtr process, int kind);

    // 1 = USER objects: windows, menus, cursors.
    private static int UserObjects() => GetGuiResources(System.Diagnostics.Process.GetCurrentProcess().Handle, 1);

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 300);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
        var list = new ListBox { Dock = DockStyle.Right, Width = 100 };
        Controls.Add(panel);
        Controls.Add(list);

        Shown += (_, _) =>
        {
            var layouts = 0;
            panel.Layout += (_, _) => layouts++;

            for (var i = 0; i < 200; i++) panel.Controls.Add(new Label { Text = $"order {i}" });
            Console.WriteLine($"layout passes without SuspendLayout: {layouts}");

            var before = UserObjects();
            foreach (var control in panel.Controls.Cast<Control>().ToArray()) panel.Controls.Remove(control);
            Console.WriteLine($"after Remove: USER objects freed = {before - UserObjects() >= 200}");

            layouts = 0;
            panel.SuspendLayout();
            var labels = Enumerable.Range(0, 200).Select(i => new Label { Text = $"order {i}" }).ToArray();
            panel.Controls.AddRange(labels);
            panel.ResumeLayout();
            Console.WriteLine($"layout passes with SuspendLayout: {layouts}");

            before = UserObjects();
            while (panel.Controls.Count > 0) panel.Controls[0].Dispose();
            Console.WriteLine($"after Dispose: USER objects freed = {before - UserObjects() >= 200}");

            list.BeginUpdate();
            for (var i = 0; i < 10_000; i++) list.Items.Add($"order {i}");
            list.EndUpdate();
            Console.WriteLine($"items: {list.Items.Count}");
        };
    }
}
```

</details>

## 3. 🔴 Безопасная отписка

**Задача:** оформите подписку как объект `IDisposable`, который освобождается вместе с формой.

<details><summary>Подсказка</summary>

`Disposed`, `IContainer`.

</details>

<details><summary>Решение</summary>

```csharp
sealed class Subscription(Action unsubscribe) : IDisposable
{
    public void Dispose() => unsubscribe();
}

// in the form
Prices.Changed += OnPricesChanged;
var subscription = new Subscription(() => Prices.Changed -= OnPricesChanged);
Disposed += (_, _) => subscription.Dispose();
```

</details>

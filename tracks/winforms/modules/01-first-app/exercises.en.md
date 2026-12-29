---
title: "Exercises: First app"
lang: en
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

# Exercises: First app

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 The OrderDesk window

**Task:** a 420×160 form with a title and a "No orders yet" label; after showing, print the number of controls.

**Expected result:**

```text
controls: 1 (Label)
```

<details><summary>Hint</summary>

`ClientSize`, `Controls.Add`, `Shown`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Unsaved data

**Task:** the first close attempt is canceled, the second succeeds.

**Expected result:**

```text
after first Close: visible=True
```

<details><summary>Hint</summary>

`OnFormClosing`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Two windows

**Task:** an application with two windows that ends after the last one is closed.

**Expected result:**

```text
last window closed, leaving the message loop
```

<details><summary>Hint</summary>

`ApplicationContext`, `ExitThread`.

</details>

<details><summary>Solution</summary>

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

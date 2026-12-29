---
title: "Controls and events: advanced"
lang: en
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

# Controls and events: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## One handler for several controls

A handler method may serve many controls: `sender` says which one fired, and extra data is conveniently kept in `Tag`. Lambdas are shorter but capture variables.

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

- `i` in the lambda is `3` for every button: the `for` variable is one for the whole loop. `city` is declared inside the body and is separate per iteration.
- The `OnCityClick` method could be unsubscribed. A lambda cannot be unsubscribed unless the delegate is kept in a variable.

## Custom events

When several controls form one block, expose not a button click but an event with a domain meaning.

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

The form does not know what `OrderInput` is made of: it can be reworked without touching the form. For controls with a designer a `UserControl` does the same ([module 11](../11-custom-controls/basics.en.md)).

## Keyboard

A key press gives `KeyDown`, then `KeyPress` (for characters only), then `KeyUp`. With `KeyPreview = true` the form gets the events before the focused control.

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

`SendKeys` stands in for the user here. `e.Handled = true` in `KeyPress` kept the letter out of the box. It does not protect against pasting: the value is still validated ([module 08](../08-validation/basics.en.md)).

## Disposing controls

A control holds Windows resources and is released with `Dispose`. A form disposes everything in its `Controls`, but not what was removed from the collection.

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

The removed button stayed undisposed — a handle leak if done repeatedly. Dispose dynamically removed controls explicitly: `removed.Dispose()`.

## Best practices

- Keep handlers thin: read input, call a logic method, show the result.
- Name handlers by meaning: `saveButton_Click` or `OnSaveClick`.
- `async void` only in handlers, with `try/catch` inside.

## Common mistakes

- ❌ A `for` variable in a lambda.
- ❌ `Controls.Clear()` without disposing the controls.
- ❌ Calling a handler by hand (`saveButton_Click(null, null!)`) instead of a shared method.

## Comparison with other tracks

In [WPF](../../../wpf/modules/08-routed-events-and-input/basics.en.md) events travel the element tree; in WinForms only the control where it happened gets the event.

## Related materials

- [01 · First app](../01-first-app/expert.en.md)

## Sources

- [Keyboard events](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/input-keyboard/events)
- [Control.Dispose](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.dispose)

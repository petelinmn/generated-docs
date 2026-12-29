---
title: "Events and input: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Events and input: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Dependency properties](../07-dependency-properties/basics.en.md), [events in C#](../../../csharp/modules/09-delegates-events-lambdas/basics.en.md) · **Time:** ~1 h

## What this module is about

A click on the order number in a card is at once a click on the text, the panel, the border and the window. Who should handle it? An ordinary C# event knows only the sender, while in WPF an event **travels through the element tree**. This module explains the route and shows how one handler serves all the buttons of a panel.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Three strategies

A **routed event** is delivered not only to the element where it happened but also to its ancestors. Think of an organization: first an order goes down from the top and every manager may intercept it; then the response goes up from the bottom.

```mermaid
flowchart LR
    W[Window] -->|Preview| B[Border] -->|Preview| P[StackPanel] -->|Preview| T[TextBlock]
    T -.->|MouseDown| P -.->|MouseDown| B -.->|MouseDown| W
```

| Strategy | Direction | Example |
|---|---|---|
| tunneling | from the root to the source, named `Preview…` | `PreviewMouseDown` |
| bubbling | from the source to the root | `MouseDown`, `Click` |
| direct | the element only | `MouseEnter` |

The `Handled` property of the arguments says "the event is handled": ordinary handlers further along the route are not called.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Border x:Name="Card" Padding="10">
        <StackPanel x:Name="Panel">
            <TextBlock x:Name="Number" Text="ORD-1001" />
        </StackPanel>
    </Border>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Input;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _handleInPanel;

    public MainWindow()
    {
        InitializeComponent();

        foreach (FrameworkElement element in new FrameworkElement[] { this, Card, Panel, Number })
        {
            string name = element == this ? "Window" : element.Name;
            element.PreviewMouseDown += (_, _) => Console.WriteLine($"  Preview {name}");
            element.MouseDown += (_, e) =>
            {
                Console.WriteLine($"  MouseDown {name}");
                if (_handleInPanel && element == Panel)
                {
                    e.Handled = true;
                }
            };
        }

        Card.AddHandler(MouseDownEvent, new MouseButtonEventHandler(
            (_, e) => Console.WriteLine($"  Card sees it anyway, handled = {e.Handled}")), handledEventsToo: true);

        Loaded += (_, _) =>
        {
            Click("normal click");
            _handleInPanel = true;
            Click("panel sets Handled");
        };
    }

    private void Click(string title)
    {
        Console.WriteLine(title);
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = PreviewMouseDownEvent };
        Number.RaiseEvent(args);
        args.RoutedEvent = MouseDownEvent;
        Number.RaiseEvent(args);
    }
}
```

```text
normal click
  Preview Window
  Preview Card
  Preview Panel
  Preview Number
  MouseDown Number
  MouseDown Panel
  MouseDown Card
  Card sees it anyway, handled = False
  MouseDown Window
panel sets Handled
  Preview Window
  Preview Card
  Preview Panel
  Preview Number
  MouseDown Number
  MouseDown Panel
  Card sees it anyway, handled = True
```

- First all `Preview` events top-down, then `MouseDown` bottom-up.
- A handler added with `handledEventsToo: true` is called even after `Handled`.
- When the panel set `Handled`, the window did not see the event.

The program raises the events itself (`RaiseEvent`) to show the order without a mouse. A real click takes the same route.

## One handler for all buttons

Bubbling allows subscribing on a parent. It is written with the attached syntax `Button.Click`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="Toolbar" Button.Click="OnToolbarClick">
        <Button x:Name="PayButton" Content="Pay" Tag="pay" />
        <Button x:Name="ShipButton" Content="Ship" Tag="ship" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        PayButton.MouseLeftButtonDown += (_, _) => Console.WriteLine("MouseLeftButtonDown (never printed)");
        PayButton.PreviewMouseLeftButtonDown += (_, _) => Console.WriteLine("PreviewMouseLeftButtonDown");

        Loaded += (_, _) =>
        {
            var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = PreviewMouseLeftButtonDownEvent };
            PayButton.RaiseEvent(args);
            args.RoutedEvent = MouseLeftButtonDownEvent;
            PayButton.RaiseEvent(args);
            Console.WriteLine($"Handled by the button: {args.Handled}");

            PayButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            ShipButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        };
    }

    private void OnToolbarClick(object sender, RoutedEventArgs e)
    {
        var button = (Button)e.OriginalSource;
        Console.WriteLine($"Toolbar: sender = {sender.GetType().Name}, source = {button.Name}, action = {button.Tag}");
    }
}
```

```text
PreviewMouseLeftButtonDown
Handled by the button: True
Toolbar: sender = StackPanel, source = PayButton, action = pay
Toolbar: sender = StackPanel, source = ShipButton, action = ship
```

- `sender` is the element **the handler is attached to**; `OriginalSource` and `Source` tell where the event came from.
- `MouseLeftButtonDown` on the button was not printed: the button marks it handled and turns it into `Click`. So intercept `PreviewMouseLeftButtonDown`.

## When to use

| Task | Solution |
|---|---|
| a button action | a [command](../06-mvvm-and-commands/basics.en.md) |
| identical buttons in a list | a command with `CommandParameter`, or a parent handler |
| block input before the control gets it | a tunneling event and `Handled` |
| reacting to a value change | binding rather than `TextChanged` |

The browser has [the same phases](../../../javascript/overview.en.md), capture and bubble, and `Handled` resembles `stopPropagation`.

## Try it yourself

<details><summary>Set <code>Handled</code> in the window's <code>PreviewMouseDown</code>. What is printed?</summary>

No further ordinary handlers run, neither `Preview` nor `MouseDown`: the program raises both with the same arguments object with `Handled = true`, so only the `handledEventsToo` subscription sees it.

</details>

<details><summary>How does <code>sender</code> differ from <code>e.Source</code> in the toolbar handler?</summary>

`sender` is always the panel, `Source` the pressed button.

</details>

## Beginner mistakes

- ❌ Casting `sender` to `Button` in a panel handler → ✅ `e.Source`.
- ❌ Expecting `MouseLeftButtonDown` from a button → ✅ `Click` or `Preview`.
- ❌ Setting `Handled = true` in every handler → ✅ only when the event really must stop.

## Summary

- `Preview` goes down, the main event goes up.
- `Handled` stops ordinary handlers.
- A handler on a parent serves all descendants.
- Controls may swallow input events.

**Next:** how to define the look of elements for the whole application — [09 · Resources, styles, triggers](../09-resources-styles-triggers/basics.en.md).

## Related materials

- [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md)

## Sources

- [Routed events overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/routed-events-overview)
- [Input overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/input-overview)

---
title: "Events and input: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Events and input: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Your own routed event

An event is registered in a static field like a dependency property. A **class handler** (`RegisterClassHandler`) applies to all instances of a type and runs before instance handlers — this is how controls implement their built-in reaction.

`OrderRow.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class OrderRow : TextBlock
{
    public static readonly RoutedEvent ApprovedEvent = EventManager.RegisterRoutedEvent(
        "Approved", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(OrderRow));

    static OrderRow() =>
        EventManager.RegisterClassHandler(typeof(OrderRow), ApprovedEvent,
            new RoutedEventHandler((_, _) => Console.WriteLine("class handler")));

    public event RoutedEventHandler Approved
    {
        add => AddHandler(ApprovedEvent, value);
        remove => RemoveHandler(ApprovedEvent, value);
    }

    public void Approve() => RaiseEvent(new RoutedEventArgs(ApprovedEvent, this));
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="List" local:OrderRow.Approved="OnApproved">
        <local:OrderRow x:Name="Row" Text="ORD-1001" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Row.Approved += (_, _) => Console.WriteLine("instance handler");
        Loaded += (_, _) => Row.Approve();
    }

    private void OnApproved(object sender, RoutedEventArgs e) =>
        Console.WriteLine($"parent handler: {((OrderRow)e.Source).Text}");
}
```

```text
class handler
instance handler
parent handler: ORD-1001
```

## Keyboard, text input and focus

A key press gives `KeyDown`, while a typed character is a separate `TextInput` event that respects the keyboard layout. It is convenient to filter typed characters in `PreviewTextInput`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel>
        <TextBox x:Name="QuantityBox" PreviewTextInput="OnQuantityInput" />
        <TextBox x:Name="CommentBox" PreviewKeyDown="OnCommentKey" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Input;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            QuantityBox.Focus();
            Console.WriteLine($"Focused: {((FrameworkElement)Keyboard.FocusedElement).Name}");
            Type("4");
            Type("x");
            Type("2");
            Console.WriteLine($"Quantity box: {QuantityBox.Text}");

            QuantityBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            Console.WriteLine($"After Tab: {((FrameworkElement)Keyboard.FocusedElement).Name}");

            var escape = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this)!, 0, Key.Escape)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent
            };
            CommentBox.Text = "draft";
            CommentBox.RaiseEvent(escape);
            Console.WriteLine($"Comment after Esc: \"{CommentBox.Text}\", handled = {escape.Handled}");
        };
    }

    private void Type(string text) =>
        TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, QuantityBox, text));

    private void OnQuantityInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !e.Text.All(char.IsAsciiDigit);

    private void OnCommentKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            CommentBox.Clear();
            e.Handled = true;
        }
    }
}
```

```text
Focused: QuantityBox
Quantity box: 42
After Tab: CommentBox
Comment after Esc: "", handled = True
```

An input filter is a convenience, not validation: pasting goes through the `Paste` command and assignment from code also bypasses `PreviewTextInput`. The value is checked separately ([module 12](../12-validation/basics.en.md)).

There is **keyboard focus** (one element in the whole application) and **logical focus** (remembered in each focus scope: menu, toolbar, window). `Focus()` returns `false` if the element cannot take focus.

## Best practices

- Define hotkeys with `KeyBinding` rather than parsing `KeyDown`.
- Set the initial focus in `Loaded` or with `FocusManager.FocusedElement`.
- For dragging capture the mouse (`CaptureMouse`) and release it; handle `LostMouseCapture`.

## Common mistakes

- ❌ A `PreviewTextInput` filter as the only check → ✅ validate the value in the model.
- ❌ `Focus()` in the window constructor → ✅ in `Loaded`.
- ❌ Forgetting `ReleaseMouseCapture` → ✅ otherwise the rest of the UI gets no clicks.

## Comparison with other tracks

In [React](../../../react/overview.en.md) events also bubble through the component tree; [Unity UI Toolkit](../../../unity/modules/06-ui/basics.en.md) has phases similar to tunneling and bubbling.

## Related materials

- [15 · Custom controls](../15-custom-controls/advanced.en.md)

## Sources

- [Marking routed events as handled](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/marking-routed-events-as-handled-and-class-handling)
- [Focus overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/focus-overview)

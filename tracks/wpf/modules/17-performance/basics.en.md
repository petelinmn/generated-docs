---
title: "Performance: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Data binding](../05-data-binding/basics.en.md), [13 · Threading and async](../13-threading-and-async/basics.en.md) · **Time:** ~1 h

## What this module is about

The operator keeps **OrderDesk** open all day. By evening it takes a gigabyte and responds with delay. There are usually three causes: work on the UI thread, too many elements and objects that are never released.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Where leaks come from

The garbage collector frees an object when nothing reachable from the roots refers to it. A **leak** in .NET is a forgotten reference: a long-lived object holds a short-lived one. Like your phone number kept by a mailing list: until you unsubscribe, you are remembered.

```mermaid
flowchart LR
    R["static object"] -->|event handler| V["view"] --> T["its whole visual tree"]
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <TextBlock Text="leaks" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace OrderDesk;

public class Prices
{
    public static Prices Current { get; } = new();

    public event EventHandler? Changed;

    public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
}

public class PlainOrder
{
    public string Customer { get; set; } = "Anna";
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var probes = new (string Name, WeakReference Ref)[]
            {
                ("static event", StrongEvent()),
                ("weak event", WeakEvent()),
                ("AddValueChanged", Descriptor(remove: false)),
                ("...and removed", Descriptor(remove: true)),
                ("binding, no INPC", Bound(BindingMode.OneWay)),
                ("same, OneTime", Bound(BindingMode.OneTime)),
            };

            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            foreach (var (name, reference) in probes)
                Console.WriteLine($"{name,-18} {(reference.IsAlive ? "still alive" : "collected")}");
        };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference StrongEvent()
    {
        var box = new TextBox();
        Prices.Current.Changed += (_, _) => box.Text = "new price";
        return new WeakReference(box);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference WeakEvent()
    {
        var view = new PriceView();
        WeakEventManager<Prices, EventArgs>.AddHandler(Prices.Current, nameof(Prices.Changed), view.OnChanged);
        return new WeakReference(view);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Descriptor(bool remove)
    {
        var box = new TextBox();
        var property = DependencyPropertyDescriptor.FromProperty(TextBox.TextProperty, typeof(TextBox));
        EventHandler handler = (_, _) => { };
        property.AddValueChanged(box, handler);
        if (remove) property.RemoveValueChanged(box, handler);
        return new WeakReference(box);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Bound(BindingMode mode)
    {
        var order = new PlainOrder();
        var text = new TextBlock();
        text.SetBinding(TextBlock.TextProperty,
            new Binding(nameof(PlainOrder.Customer)) { Source = order, Mode = mode });
        return new WeakReference(order);
    }
}

public class PriceView
{
    public void OnChanged(object? sender, EventArgs e) { }
}
```

```text
static event       still alive
weak event         collected
AddValueChanged    still alive
...and removed     collected
binding, no INPC   still alive
same, OneTime      collected
```

- A lambda subscribed to a long-lived event captured `box` and keeps it.
- `WeakEventManager` holds a weak reference to the subscriber.
- `DependencyPropertyDescriptor` lets you watch a [dependency property](../07-dependency-properties/basics.en.md) from outside the control; after `AddValueChanged` the object is kept until `RemoveValueChanged` is called.
- Binding to a property of an object **without** `INotifyPropertyChanged` that is not a dependency property makes WPF subscribe through a `PropertyDescriptor` (a property description from `System.ComponentModel`), and the source object is retained. `OneTime` or implementing `INotifyPropertyChanged` removes this.

## Responsiveness

Anything longer than a frame (about 16 ms) is noticeable. Long work goes to the [background](../13-threading-and-async/basics.en.md), long lists are [virtualized](../11-items-and-collections/advanced.en.md), images are loaded at the needed size (`BitmapImage.DecodePixelWidth`).

## When to use

Optimize after measuring, not in advance: first find what is slow. Free habits — unsubscribing, virtualization, `INotifyPropertyChanged` — are always followed.

| Symptom | Look for |
|---|---|
| the window freezes | work on the UI thread |
| memory grows as windows open | subscriptions and timers |
| scrolling lags | virtualization, a heavy row template |

## Try it yourself

<details><summary>Add <code>INotifyPropertyChanged</code> to <code>PlainOrder</code>. What happens to the <code>binding</code> line?</summary>

`collected`: WPF uses a weak subscription to `PropertyChanged`.

</details>

<details><summary>Why is an unstopped <code>DispatcherTimer</code> in a window dangerous?</summary>

The dispatcher holds the timer, the timer the handler, the handler the window.

</details>

## Beginner mistakes

- ❌ Subscribing without unsubscribing → ✅ unsubscribe in `Unloaded`/`Closed` or use a weak event.
- ❌ Optimizing blindly → ✅ a profiler.
- ❌ `GC.Collect()` as a cure → ✅ find the reference.

## Summary

- A leak is a forgotten reference from a long-lived object.
- Events, descriptors, timers and bindings without notifications are the main sources.
- Responsiveness means a free UI thread.

**Next:** how to check all this automatically — [18 · Testing](../18-testing/basics.en.md).

## Related materials

- [11 · Items and collections](../11-items-and-collections/advanced.en.md)

## Sources

- [Weak event patterns](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/weak-event-patterns)
- [Optimizing data binding](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-data-binding)

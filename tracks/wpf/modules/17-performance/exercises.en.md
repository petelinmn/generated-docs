---
title: "Exercises: Performance"
lang: en
track: wpf
kind: module
doc: exercises
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 Find the leaks

**Task:** show with a `WeakReference` check that a subscription to a long-lived event retains an element, and fix it.

**Expected result:**

```text
weak event         collected
```

<details><summary>Hint</summary>

`WeakEventManager`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A brush on another thread

**Task:** read a brush color from the thread pool without an exception.

**Expected result:**

```text
frozen read from another thread: #FFFF0000
```

<details><summary>Hint</summary>

`Freeze()`.

</details>

<details><summary>Solution</summary>

```csharp
using System.Windows;
using System.Windows.Media;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var plain = new SolidColorBrush(Colors.Red);
            var frozen = new SolidColorBrush(Colors.Red);
            frozen.Freeze();

            foreach (var (name, brush) in new[] { ("plain", plain), ("frozen", frozen) })
            {
                var result = await Task.Run(() =>
                {
                    try { return brush.Color.ToString(); }
                    catch (InvalidOperationException e) { return e.GetType().Name; }
                });
                Console.WriteLine($"{name,-6} read from another thread: {result}");
            }

            Console.WriteLine($"render tier: {RenderCapability.Tier >> 16}");
        };
    }
}
```

</details>

## 3. 🔴 Binding without notifications

**Task:** fix the `binding, no INPC` line without switching to `OneTime`.

**Expected result:**

```text
binding, no INPC   collected
```

<details><summary>Hint</summary>

`INotifyPropertyChanged`.

</details>

<details><summary>Solution</summary>

```csharp
public class PlainOrder : System.ComponentModel.INotifyPropertyChanged
{
    public string Customer { get; set; } = "Anna";

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
}
```

</details>

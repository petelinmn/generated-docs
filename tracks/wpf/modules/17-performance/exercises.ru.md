---
title: "Упражнения: Производительность"
lang: ru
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

# Упражнения: Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Найти утечки

**Задача:** покажите `WeakReference`-проверкой, что подписка на долгоживущее событие удерживает элемент, и исправьте.

**Ожидаемый результат:**

```text
weak event         collected
```

<details><summary>Подсказка</summary>

`WeakEventManager`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Кисть в другом потоке

**Задача:** прочитайте цвет кисти из пула потоков без исключения.

**Ожидаемый результат:**

```text
frozen read from another thread: #FFFF0000
```

<details><summary>Подсказка</summary>

`Freeze()`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Привязка без уведомлений

**Задача:** исправьте строку `binding, no INPC`, не меняя режим на `OneTime`.

**Ожидаемый результат:**

```text
binding, no INPC   collected
```

<details><summary>Подсказка</summary>

`INotifyPropertyChanged`.

</details>

<details><summary>Решение</summary>

```csharp
public class PlainOrder : System.ComponentModel.INotifyPropertyChanged
{
    public string Customer { get; set; } = "Anna";

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
}
```

</details>

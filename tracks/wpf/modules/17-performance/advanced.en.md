---
title: "Performance: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Freezing

[`Freezable`](../07-dependency-properties/advanced.en.md) objects (brushes, pens, geometries, images) become immutable after `Freeze()`: WPF stops tracking their changes, and any thread may use them.

`MainWindow.xaml.cs`:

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

```text
plain  read from another thread: InvalidOperationException
frozen read from another thread: #FFFF0000
render tier: 2
```

An unfrozen brush belongs to the thread that created it. `render tier: 2` is full hardware acceleration on the machine that ran the example.

## Layout and the visual tree

- Every extra level costs `Measure` and `Arrange`; in row templates it multiplies by the number of rows.
- `Canvas` is cheaper than `Grid` but computes nothing by itself.
- `Visibility.Collapsed` removes from layout, `Hidden` does not.
- Changes of `RenderTransform` and `Opacity` do not trigger layout.
- `UpdateLayout()` in a loop recomputes layout each time.

## How to measure

The Visual Studio performance profiler (CPU, memory, object graph), `dotnet-counters` and `dotnet-gcdump` for the memory of a running process, the debugger's XAML tools (Live Visual Tree). To find a leak: open and close a window several times, take two dumps and look at who holds the extra instances.

> ⚠️ Проверить: profiler tool names and menus depend on the installed Visual Studio version; they were not run here.

## Startup

Speed it up with deferred loading: show the window, fetch data afterwards. `ReadyToRun` at publish time cuts JIT compilation ([deployment](../20-deployment-and-interop/basics.en.md)).

## Best practices

- Freeze resources created in code.
- Remove subscriptions symmetrically.
- Test for leaks with a `WeakReference`.

## Common mistakes

- ❌ Losing virtualization for a `ScrollViewer`.
- ❌ Loading 4000 px photos for thumbnails.
- ❌ Unsubscribing in `Unloaded` only while the element is loaded again — subscribe in `Loaded` then.

## Comparison with other tracks

The same event leaks are covered in [C#](../../../csharp/overview.en.md): WPF adds descriptors and bindings.

## Related materials

- [16 · Graphics and animation](../16-graphics-and-animation/advanced.en.md)

## Sources

- [Optimizing WPF application performance](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-wpf-application-performance)
- [Freezable objects overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/freezable-objects-overview)

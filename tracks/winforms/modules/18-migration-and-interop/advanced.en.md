---
title: "Migration and interop: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Migration and interop: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## WPF inside WinForms

`ElementHost` is a WinForms control hosting a WPF tree. Add `<UseWPF>true</UseWPF>` to the project. The other direction is `WindowsFormsHost` in WPF.

`MainForm.cs`:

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

```text
Discount: 15%
host is a WinForms control: True
```

- A WPF event changes a WinForms control with no thread switching: both live on one UI thread.
- The `Wpf = System.Windows.Controls` alias separates the same-named `Button`, `Label` and other types.

## Moving from .NET Framework

1. Convert the project to the SDK format with `<UseWindowsForms>true</UseWindowsForms>`, packages to `PackageReference`.
2. Change `TargetFramework` to `net10.0-windows`.
3. Replace what is gone: some old controls (`DataGrid`, `ContextMenu`, `MainMenu`, `ToolBar`, `StatusBar`), `BinaryFormatter`, AppDomains, Remoting.
4. Check third-party components and ActiveX.
5. Open every form in the designer and check scaling: the default font changed.

## The clipboard without BinaryFormatter

`BinaryFormatter` could run arbitrary code while reading foreign data and was removed in .NET 9. In .NET 10 put JSON for your own types and read it typed.

`MainForm.cs`:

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

```text
has format: True
read back: True, Order { Id = 42, Customer = Anna }
```

The example uses a `DataObject` directly and leaves the user's clipboard alone; `Clipboard.SetDataAsJson` and `Clipboard.TryGetData` do the same with the real clipboard.

## Best practices

- Migrate first without redesigning the UI, improve later.
- Keep P/Invoke declarations in one class.
- Validate data from outside (clipboard, messages).

## Common mistakes

- ❌ Changing the framework, architecture and UI at once.
- ❌ Caching a window handle without regard to recreation (`RecreatingHandle`).
- ❌ A modeless WPF window from WinForms without keyboard setup (`ElementHost.EnableModelessKeyboardInterop`).

## Comparison with other tracks

Rewriting in [WPF](../../../wpf/overview.en.md) or for the web is a project of its own. A hybrid through `ElementHost` lets you move one panel at a time.

## Related materials

- [17 · Settings and deployment](../17-settings-and-deployment/basics.en.md)

## Sources

- [ElementHost](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.integration.elementhost)
- [Migrate from .NET Framework](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/migration/)
- [BinaryFormatter removal](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/)

---
title: "Testing: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md), [13 · Threading and async](../13-threading-and-async/basics.en.md) · **Time:** ~1 h

## What this module is about

The total calculation in **OrderDesk** broke after a property rename, and the operator noticed it, not the developer. Tests are needed: fast ones for view model logic and a few for the view itself.

## Preparation

Two projects in one solution: the application and the tests.

```powershell
dotnet new sln -n Code
dotnet new wpf -n OrderDesk
dotnet new classlib -n OrderDesk.Tests
dotnet sln add OrderDesk OrderDesk.Tests
```

`OrderDesk.Tests/OrderDesk.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="4.0.4" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\OrderDesk\OrderDesk.csproj" />
  </ItemGroup>

</Project>
```

`global.json` in the solution root selects the runner xUnit v3 uses:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

Run with `dotnet test` in the solution folder.

## What to test and how

```mermaid
flowchart TD
    V["view model tests<br>many, milliseconds, no window"] --> E["element tests<br>fewer, STA thread"] --> U["UI tests<br>few, real application"]
```

[MVVM](../06-mvvm-and-commands/basics.en.md) exists partly for this: a view model knows nothing about WPF elements and is checked by an ordinary test.

`OrderDesk/OrderViewModel.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class OrderViewModel : INotifyPropertyChanged
{
    private int _quantity = 1;

    public decimal Price { get; init; } = 100m;

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity == value) return;
            _quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Total));
        }
    }

    public decimal Total => Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
```

`OrderDesk.Tests/ViewModelTests.cs`:

```csharp
using Xunit;

namespace OrderDesk.Tests;

public class ViewModelTests
{
    [Fact]
    public void Changing_quantity_notifies_total()
    {
        var model = new OrderViewModel();
        var changed = new List<string?>();
        model.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        model.Quantity = 3;

        Assert.Equal(300m, model.Total);
        Assert.Equal(["Quantity", "Total"], changed);
    }
}
```

## Element tests

WPF elements can be created only on an **STA** (single-threaded apartment) thread, and a test thread is not one. A helper runs the test body on a new STA thread and carries the exception back.

`OrderDesk/OrderView.xaml`:

```xml
<UserControl x:Class="OrderDesk.OrderView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <StackPanel>
        <TextBox x:Name="QuantityBox" Text="{Binding Quantity, UpdateSourceTrigger=PropertyChanged}" />
        <TextBlock x:Name="TotalText" Text="{Binding Total, StringFormat=N2}" />
    </StackPanel>
</UserControl>
```

`OrderDesk/OrderView.xaml.cs`:

```csharp
using System.Windows.Controls;

namespace OrderDesk;

public partial class OrderView : UserControl
{
    public OrderView() => InitializeComponent();
}
```

`OrderDesk/MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <local:OrderView />
</Window>
```

`OrderDesk/MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new OrderViewModel();
    }
}
```

`OrderDesk.Tests/Sta.cs`:

```csharp
using System.Runtime.ExceptionServices;
using System.Windows.Threading;

namespace OrderDesk.Tests;

public static class Sta
{
    // WPF elements require a single-threaded apartment; test threads are MTA
    public static void Run(Action test)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { test(); }
            catch (Exception e) { failure = e; }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) ExceptionDispatchInfo.Throw(failure);
    }

    // Lets queued bindings and layout run
    public static void DoEvents() =>
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
}
```

`OrderDesk.Tests/ViewTests.cs`:

```csharp
using System.Diagnostics;
using System.Windows.Controls;
using Xunit;

namespace OrderDesk.Tests;

public class ViewTests
{
    [Fact]
    public void Typed_quantity_updates_total() => Sta.Run(() =>
    {
        var view = new OrderView { DataContext = new OrderViewModel() };
        Sta.DoEvents();

        // x:Name fields are internal, so tests look elements up by name
        ((TextBox)view.FindName("QuantityBox")).Text = "3";
        Sta.DoEvents();

        Assert.Equal(300m.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
            ((TextBlock)view.FindName("TotalText")).Text);
    });

    [Fact]
    public void View_has_no_binding_errors() => Sta.Run(() =>
    {
        var listener = new ErrorListener();
        PresentationTraceSources.Refresh();
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
        PresentationTraceSources.DataBindingSource.Listeners.Add(listener);
        try
        {
            _ = new OrderView { DataContext = new OrderViewModel() };
            Sta.DoEvents();
            Assert.Empty(listener.Messages);
        }
        finally
        {
            PresentationTraceSources.DataBindingSource.Listeners.Remove(listener);
        }
    });

    private sealed class ErrorListener : TraceListener
    {
        public List<string> Messages { get; } = [];
        public override void Write(string? message) { }
        public override void WriteLine(string? message) => Messages.Add(message ?? "");
    }
}
```

No window is needed: the element is created by itself, and `DoEvents` lets queued bindings run. All three tests pass. With `Totl` instead of `Total` in the markup both view tests fail:

```text
Assert.Equal() Failure: Strings differ
Assert.Empty() Failure: Collection was not empty
Collection: ["BindingExpression path error: 'Totl' property not "···]
```

## When to use

| What to check | Test |
|---|---|
| calculations, commands, validation | view model |
| bindings, templates, a custom control | element in STA |
| an end-to-end scenario | UI Automation (the Windows interface through which one program drives another's elements) |

## Try it yourself

<details><summary>Remove <code>Sta.Run</code> from a view test. What happens?</summary>

Creating `OrderView` throws `InvalidOperationException`: the calling thread must be STA.

</details>

<details><summary>Remove the second <code>DoEvents</code> in the first view test. Does it pass?</summary>

Plain bindings update immediately, so it passes; but relying on that is fragile: queued work does not run without `DoEvents`.

</details>

## Beginner mistakes

- ❌ Logic in code-behind → ✅ in the view model.
- ❌ A view test on an ordinary thread → ✅ STA.
- ❌ `Thread.Sleep` to wait for a binding → ✅ drain the dispatcher queue.

## Summary

- Most tests target view models.
- Elements are tested in STA without a window.
- Binding errors can be turned into a failing test.

**Next:** how to assemble an application of many view models and services — [19 · Application architecture](../19-application-architecture/basics.en.md).

## Related materials

- [Windows Forms: testing](../../../winforms/modules/15-testing/basics.en.md)
- [C#](../../../csharp/overview.en.md)

## Sources

- [xUnit.net v3: getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [PresentationTraceSources](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.presentationtracesources)

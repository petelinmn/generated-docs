---
title: "Exercises: Testing"
lang: en
track: wpf
kind: module
doc: exercises
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A view model test

**Task:** check that changing the quantity changes the total and announces it.

**Expected result:** the test passes.

<details><summary>Hint</summary>

`PropertyChanged`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A view test

**Task:** type a quantity into the `TextBox` and check the total text.

**Expected result:** the test passes on STA.

<details><summary>Hint</summary>

`Sta.Run`, `FindName`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Binding errors

**Task:** break a binding path and make a test fail.

**Expected result:**

```text
Assert.Empty() Failure: Collection was not empty
```

<details><summary>Hint</summary>

`PresentationTraceSources`.

</details>

<details><summary>Solution</summary>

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

</details>

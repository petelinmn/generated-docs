---
title: "Testing: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [14 · Application architecture](../14-application-architecture/basics.en.md), [10 · Threading and async](../10-threading-and-async/basics.en.md) · **Time:** ~1 h

## What this module is about

In **OrderDesk** the rules live in a presenter. Now they should be checked automatically, along with the real buttons and bindings on the form. After this module you can write tests for presenters and for controls.

## Preparation

A separate `OrderDesk.Tests` project with the `xunit.v3` package. xUnit v3 projects are executables, so plain `dotnet run` runs them.

`OrderDesk.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="3.*" />
  </ItemGroup>

</Project>
```

In a real solution add a reference to the application project; in the example the classes under test live in the test file.

## Two kinds of tests

```mermaid
flowchart TD
    P["presenter and model tests: no windows, many, fast"]
    C["control tests: STA thread, a real form, fewer"]
    U["UI Automation: running application, few"]
    P --- C --- U
```

**STA** is the thread mode Windows windows require ([module 01](../01-first-app/basics.en.md)). xUnit runs tests on pool threads, so a test with controls creates its own STA thread.

`Tests.cs`:

```csharp
using System.Runtime.ExceptionServices;
using Xunit;

namespace OrderDesk.Tests;

public static class Sta
{
    // Controls require an STA thread; xUnit runs tests on pool (MTA) threads.
    public static void Run(Action test)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try { test(); }
            catch (Exception e) { failure = ExceptionDispatchInfo.Capture(e); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        failure?.Throw();
    }
}

public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
    void ShowError(string message);
}

public sealed class OrderPresenter
{
    public List<string> Saved { get; } = [];

    public OrderPresenter(IOrderView view) => view.SaveRequested += (_, _) =>
    {
        if (string.IsNullOrWhiteSpace(view.Customer)) view.ShowError("Enter a name");
        else Saved.Add(view.Customer.Trim());
    };
}

public sealed class FakeView : IOrderView
{
    public string Customer { get; set; } = "";
    public string Error { get; private set; } = "";
    public event EventHandler? SaveRequested;
    public void ShowError(string message) => Error = message;
    public void Save() => SaveRequested?.Invoke(this, EventArgs.Empty);
}

public class PresenterTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_is_rejected(string name)
    {
        var view = new FakeView { Customer = name };
        var presenter = new OrderPresenter(view);

        view.Save();

        Assert.Equal("Enter a name", view.Error);
        Assert.Empty(presenter.Saved);
    }

    [Fact]
    public void Name_is_trimmed()
    {
        var view = new FakeView { Customer = " Anna " };
        var presenter = new OrderPresenter(view);

        view.Save();

        Assert.Equal(["Anna"], presenter.Saved);
    }
}

public class ControlTests
{
    [Fact]
    public void Click_reaches_the_handler_on_a_shown_form() => Sta.Run(() =>
    {
        using var form = new Form { ShowInTaskbar = false };
        var button = new Button();
        var clicks = 0;
        button.Click += (_, _) => clicks++;
        form.Controls.Add(button);

        button.PerformClick();
        Assert.Equal(0, clicks); // not visible yet: the click is ignored

        form.Show();
        button.PerformClick();
        Assert.Equal(1, clicks);
    });

    [Fact]
    public void Binding_needs_a_binding_context() => Sta.Run(() =>
    {
        var model = new { Name = "Anna" };
        using var form = new Form { ShowInTaskbar = false };
        var box = new TextBox();
        box.DataBindings.Add("Text", model, "Name");
        form.Controls.Add(box);
        Assert.Equal("", box.Text);

        form.Show();
        Assert.Equal("Anna", box.Text);
    });
}
```

Run `dotnet run` in the test folder; the summary line:

```text
OrderDesk.Tests  Total: 5, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0
```

- `FakeView` replaces the form, so the rule is checked without a window.
- `PerformClick` on a button of an unshown form does nothing: a test would pass vacuously if it did not check.
- Binding moves a value only once the form has a binding context — here after `Show`.
- `ShowInTaskbar = false` keeps the test form out of the taskbar.

## When to use

| Test | Catches | Misses |
|---|---|---|
| presenter | rule errors | wrong bindings and subscriptions |
| controls on STA | subscriptions, bindings, availability | the look on screen |
| UI Automation | a whole scenario | explains little when it fails |

## Try it yourself

<details><summary>Remove <code>SetApartmentState</code> and put a <code>ComboBox</code> with autocomplete on the form. What happens?</summary>

An exception saying the thread must be in STA mode before OLE calls.

</details>

<details><summary>Remove <code>Trim()</code> from the presenter. Which test fails?</summary>

<code>Name_is_trimmed</code>.

</details>

## Beginner mistakes

- ❌ Testing only through the window → ✅ the presenter first.
- ❌ `Thread.Sleep` to wait for a result → ✅ await the task.
- ❌ Leaving forms undisposed → ✅ `using`.

## Summary

- Rules are checked without windows.
- Controls on an STA thread.
- Some behavior needs a shown form.

**Next:** tests will not notice an application eating memory and handles over a day. That is [16 · Performance and resources](../16-performance-and-resources/basics.en.md).

## Related materials

- [C#: testing](../../../csharp/modules/16-testing-unit/basics.en.md)

## Sources

- [xUnit v3 getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Testing in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/)

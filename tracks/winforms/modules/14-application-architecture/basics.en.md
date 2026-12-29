---
title: "Application architecture: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Data binding](../06-data-binding/basics.en.md), [C#: interfaces](../../../csharp/modules/04-oop-basics/overview.en.md) · **Time:** ~1 h

## What this module is about

The **OrderDesk** order form validates input, computes a discount and writes to storage — all in a button handler. To check the rule "a name is required" you must open the window and click. After this module you can move the rules into a class that knows nothing about WinForms.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## MVP

**MVP** (Model–View–Presenter): the **View** is a form behind an interface, able to show and to report actions; the **Presenter** decides what to do; the **Model** is data and rules. The patterns in general are covered by the [software design](../../../software-design/overview.en.md) track.

```mermaid
flowchart LR
    V["MainForm : IOrderView"] -->|SaveRequested| P["OrderPresenter"]
    P -->|ShowError, ShowSaved| V
    P --> S["IOrderStore"]
```

Like an actor and a prompter: the form performs, but does not decide what to say.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
    void ShowError(string message);
    void ShowSaved(int count);
}

public interface IOrderStore
{
    int Count { get; }
    void Add(string customer);
}

public sealed class MemoryOrderStore : IOrderStore
{
    private readonly List<string> _orders = [];
    public int Count => _orders.Count;
    public void Add(string customer) => _orders.Add(customer);
}

public sealed class OrderPresenter
{
    public OrderPresenter(IOrderView view, IOrderStore store)
    {
        view.SaveRequested += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(view.Customer))
            {
                view.ShowError("Enter a name");
                return;
            }
            store.Add(view.Customer.Trim());
            view.ShowSaved(store.Count);
        };
    }
}

public class MainForm : Form, IOrderView
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };
    private readonly Button _save = new() { Location = new Point(12, 44), Text = "Save" };
    private readonly Label _status = new() { Location = new Point(100, 49), AutoSize = true };

    public MainForm()
    {
        Text = "Order desk";
        Controls.AddRange(_customer, _save, _status);
        _save.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
        _ = new OrderPresenter(this, new MemoryOrderStore());

        Shown += (_, _) =>
        {
            _save.PerformClick();
            Console.WriteLine(_status.Text);
            _customer.Text = "Anna";
            _save.PerformClick();
            Console.WriteLine(_status.Text);
        };
    }

    public string Customer => _customer.Text;
    public event EventHandler? SaveRequested;
    public void ShowError(string message) => _status.Text = message;
    public void ShowSaved(int count) => _status.Text = $"Saved, orders: {count}";
}
```

```text
Enter a name
Saved, orders: 1
```

- `OrderPresenter` does not reference WinForms: a fake object can stand in for the form.
- The form does not validate the name and knows of the store only in the line that wires things.
- The presenter lives as long as the form holds the event subscriber, so no field is needed for it.

## When to use

| Approach | Fits | Does not fit |
|---|---|---|
| code in the form | a utility, a prototype | logic that must be tested |
| MVP | existing WinForms applications | many fields: the interface grows |
| MVVM | binding and commands, code shared with WPF or MAUI | heavy direct control manipulation |

## Try it yourself

<details><summary>Add the rule "a name has at least two letters". Which classes change?</summary>

Only <code>OrderPresenter</code>.

</details>

<details><summary>Replace <code>MemoryOrderStore</code> with file storage. What changes in the presenter?</summary>

Nothing: it depends on the interface.

</details>

## Beginner mistakes

- ❌ A presenter receiving a `TextBox` → ✅ receives strings through the interface.
- ❌ An interface with `Button SaveButton` → ✅ a `SaveRequested` event.
- ❌ Layering a 50-line utility → ✅ keep it proportionate.

## Summary

- Rules move out of the form.
- In MVP the presenter talks to the form through an interface.
- Dependencies are passed to the constructor.

**Next:** the presenter can now be checked without a window. How to write such tests and what to do about controls — [15 · Testing](../15-testing/basics.en.md).

## Related materials

- [Software design](../../../software-design/overview.en.md)
- [WPF: MVVM](../../../wpf/modules/06-mvvm-and-commands/basics.en.md)

## Sources

- [Data binding overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/data/overview)
- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

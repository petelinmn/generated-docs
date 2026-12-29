---
title: "Performance and resources: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance and resources: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Controls and events](../02-controls-and-events/basics.en.md), [05 · Forms and dialogs](../05-forms-and-dialogs/basics.en.md) · **Time:** ~45 min

## What this module is about

**OrderDesk** operators complain that by evening the application crawls. Order cards are opened hundreds of times a day, and each leaves something behind. After this module you can find and prevent the most common WinForms leaks.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## Two kinds of resources

Memory of managed objects is freed by the **garbage collector** — but only of objects nobody references. Windows windows, fonts and images are **unmanaged resources**: they are released by calling `Dispose`.

```mermaid
flowchart LR
    S["static event"] -->|delegate| F["closed CardForm"]
    F --> C["its controls and data"]
```

While the publisher lives and keeps the delegate, a closed form stays in memory — like a newspaper subscription not cancelled after moving.

## A leak through an event

`MainForm.cs`:

```csharp
using System.Runtime.CompilerServices;

namespace OrderDesk;

public static class Prices
{
    public static event EventHandler? Changed;
    public static void Raise() => Changed?.Invoke(null, EventArgs.Empty);
}

public sealed class CardForm : Form
{
    public static int Handled;

    public CardForm(bool unsubscribe)
    {
        ShowInTaskbar = false;
        Prices.Changed += OnPricesChanged;
        if (unsubscribe)
            FormClosed += (_, _) => Prices.Changed -= OnPricesChanged;
    }

    private void OnPricesChanged(object? sender, EventArgs e) => Handled++;
}

public class MainForm : Form
{
    // A separate method, so no local variable keeps the form alive.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(bool unsubscribe)
    {
        var card = new CardForm(unsubscribe);
        card.Show();
        card.Close();
        return new WeakReference(card);
    }

    public MainForm()
    {
        Text = "Order desk";
        Shown += async (_, _) =>
        {
            var leaked = OpenAndClose(unsubscribe: false);
            var clean = OpenAndClose(unsubscribe: true);
            await Task.Delay(200);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Console.WriteLine($"not unsubscribed: alive={leaked.IsAlive}");
            Console.WriteLine($"unsubscribed: alive={clean.IsAlive}");
            Prices.Raise();
            Console.WriteLine($"handlers still running in closed forms: {CardForm.Handled}");
        };
    }
}
```

```text
not unsubscribed: alive=True
unsubscribed: alive=False
handlers still running in closed forms: 1
```

- Both forms are closed and disposed. But the one subscribed to a static event stayed in memory.
- Unsubscribing in `FormClosed` let the collector remove the second form.
- `Dispose` does not help: the forgotten form's handler keeps running on every event.
- `WeakReference` and `GC.Collect` are only for the check; an application does not force collection.

## When to use

| Subscription | Unsubscribe |
|---|---|
| to your own child control | no: they die together |
| to a static event, a singleton service, `SystemEvents` | always |
| a child window to the main form | when the child closes |
| a form's timer | stop and dispose with the form |

## Try it yourself

<details><summary>Call <code>OpenAndClose(false)</code> ten times and <code>Raise</code> once. What does the counter show?</summary>

The counter grows by 10: all forgotten forms are alive and handle the event.

</details>

<details><summary>Replace the static event with an ordinary event of the main form. What changes while it is open?</summary>

Nothing: the main form lives as long as the application, and the children are retained the same way.

</details>

## Beginner mistakes

- ❌ Subscribing to `SystemEvents` and never unsubscribing → ✅ unsubscribe in `FormClosed`.
- ❌ `Controls.Clear()` → ✅ dispose removed controls.
- ❌ A `new Font` on every update → ✅ create once.

## Summary

- A publisher keeps a subscriber alive.
- `Dispose` releases windows but does not remove subscriptions to others' events.
- Unsubscribe where the form closes.

**Next:** where an application keeps its window size and settings and how to deliver it — [17 · Settings and deployment](../17-settings-and-deployment/basics.en.md).

## Related materials

- [02 · Controls and events](../02-controls-and-events/advanced.en.md)
- [C#: memory and the garbage collector](../../../csharp/modules/12-memory-and-gc/basics.en.md)

## Sources

- [Garbage collection fundamentals](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)
- [SystemEvents](https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.systemevents)

---
title: "First app: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First app: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## From Windows to a handler

Each WinForms control is an object with its own Windows window. A message arrives in `WndProc`, which turns it into an `OnXxx` call, and `OnXxx` raises the event.

```mermaid
flowchart LR
    M["WM_LBUTTONUP"] --> W["WndProc"] --> O["OnClick (virtual)"] --> E["Click event"] --> H["handlers"]
```

## The handle is created lazily

A Windows window is not created until needed. Reading the `Handle` property creates it immediately.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private const int WmClose = 0x0010;

    public MainForm()
    {
        Text = "Order desk";
        Console.WriteLine($"constructor: handle created = {IsHandleCreated}");
        var handle = Handle;
        Console.WriteLine($"after reading Handle: created = {IsHandleCreated}");
        Shown += (_, _) => Close();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmClose)
            Console.WriteLine("WndProc: WM_CLOSE");
        base.WndProc(ref m);
    }
}
```

```text
constructor: handle created = False
after reading Handle: created = True
WndProc: WM_CLOSE
```

`WndProc` is overridden to handle what has no event; calling `base.WndProc` is mandatory or the window stops working. Changing some properties (`ShowInTaskbar`, for example) recreates the handle: `HandleCreated` fires again.

## Access from another thread

Controls belong to the UI thread, but the check is on by default **only under a debugger**.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly Label _status = new() { Text = "idle", AutoSize = true };

    public MainForm()
    {
        Text = "Order desk";
        Controls.Add(_status);
        Shown += async (_, _) =>
        {
            Console.WriteLine($"checks enabled: {CheckForIllegalCrossThreadCalls}");
            await Task.Run(() =>
            {
                Console.WriteLine($"InvokeRequired in the pool: {_status.InvokeRequired}");
                try
                {
                    _status.Text = "from the pool";
                    Console.WriteLine("assignment succeeded");
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine(e.GetType().Name);
                }
            });
            CheckForIllegalCrossThreadCalls = true;
            await Task.Run(() =>
            {
                try
                {
                    _status.Text = "again";
                    Console.WriteLine("assignment succeeded");
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine($"with checks on: {e.GetType().Name}");
                }
            });
            await Task.Run(async () => await _status.InvokeAsync(() => _status.Text = "marshaled"));
            Console.WriteLine($"status: {_status.Text}");
        };
    }
}
```

```text
checks enabled: False
InvokeRequired in the pool: True
assignment succeeded
with checks on: InvalidOperationException
status: marshaled
```

Without a debugger the assignment from the pool passed silently. That does not make it allowed: the result is random crashes, broken state or a hang. The right way is `InvokeAsync` (since .NET 9), `BeginInvoke` or returning to the UI thread with `await`. More in [10 · Threading](../10-threading-and-async/basics.en.md).

## Reference

| Member | Purpose |
|---|---|
| `Application.Run(form)` / `Run(context)` / `Run()` | message loop |
| `Application.Exit()` | close all forms and leave the loops |
| `Application.ExitThread()` | leave the loop of the current thread |
| `Application.DoEvents()` | process queued messages now |
| `Application.OpenForms` | open forms |
| `Application.AddMessageFilter` | see messages before controls (`IMessageFilter`) |
| `Application.SetHighDpiMode`, `SetColorMode`, `SetDefaultFont` | global look, before any window |

## Pitfalls

1. `DoEvents` inside a handler allows the same handler to be entered again.
2. The thread check is off without a debugger.
3. An exception in the main form constructor happens before the message loop: `ThreadException` does not see it.
4. An error in `Load` may be "swallowed" under a debugger on 64-bit Windows.
5. `Application.Exit` raises `FormClosing` on every open form, and any of them may cancel the exit.
6. Controls not added to `Controls` are not disposed with the form.

> ⚠️ Проверить: item 4 is known from older descriptions of Windows behavior and was not reproduced here.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `Run(form)` | simple | the app is tied to one window |
| `ApplicationContext` | full control | you must count windows yourself |
| the default `ThreadException` dialog | nothing to write | the user "continues" with broken state |

## Code review checklist

- `Main` is marked `[STAThread]`.
- The form constructor does no long work.
- No `DoEvents` as a way to "unfreeze" a window.
- No control access from background threads.
- Unhandled exceptions are logged.
- Overridden `OnXxx` and `WndProc` call the base method.

## Interview questions

**1. What does `Application.Run` do?**

<details><summary>Answer</summary>

Shows the form and runs the message loop.

</details>

**2. Why `[STAThread]`?**

<details><summary>Answer</summary>

A COM requirement: clipboard, drag and drop, dialogs.

</details>

**3. `Load` vs `Shown`?**

<details><summary>Answer</summary>

`Load` before showing, `Shown` after the first display, once.

</details>

**4. How do you cancel a close?**

<details><summary>Answer</summary>

`FormClosing`, `e.Cancel = true`.

</details>

**5. What is `WndProc`?**

<details><summary>Answer</summary>

The Windows message handler of a control.

</details>

**6. Trick: background code changes a label and "works". Is that fine?**

<details><summary>Answer</summary>

No: the check is merely off without a debugger.

</details>

**7. What is `ApplicationContext` for?**

<details><summary>Answer</summary>

A custom rule for ending the application.

</details>

**8. Why is `DoEvents` dangerous?**

<details><summary>Answer</summary>

Reentrancy of handlers.

</details>

**9. When is the handle created?**

<details><summary>Answer</summary>

Lazily: on showing or reading `Handle`.

</details>

**10. Trick: where does an exception from an `async void` handler go?**

<details><summary>Answer</summary>

To the UI synchronization context, that is `ThreadException`.

</details>

## Cheat sheet

```text
[STAThread] → ApplicationConfiguration.Initialize() → Application.Run(form)
ctor → Load → Shown → FormClosing → FormClosed → Disposed
```

## Related materials

- [WPF: first app, expert](../../../wpf/modules/01-first-app/expert.en.md)

## Sources

- [Control.CheckForIllegalCrossThreadCalls](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.checkforillegalcrossthreadcalls)
- [Control.WndProc](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.wndproc)

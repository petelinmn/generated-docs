---
title: "First app: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First app: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [C#: classes](../../../csharp/modules/04-oop-basics/overview.en.md), [events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md) · **Time:** ~1 h

## What this module is about

An online store operator needs the **OrderDesk** program: a window with an order list that opens on a double click, waits for actions and closes with the close button. A console program cannot do that: it executes statements in order and exits. A windowed program, by contrast, does nothing most of the time and reacts to what happens: clicks, key presses, resizing.

This module creates a project, walks through the startup code, builds a first form and follows its life from the constructor to disposal. Afterwards it is clear where to write initialization code, where to write closing code and why a window can "freeze".

## Preparation

You need Windows 10 or 11 and the .NET 10 SDK. The project is created with two commands:

```powershell
dotnet new winforms -n OrderDesk
cd OrderDesk
```

The template creates `OrderDesk.csproj`, `Program.cs`, `Form1.cs` and `Form1.Designer.cs`. For the track examples delete `Form1.cs` and `Form1.Designer.cs` and use a single `MainForm.cs` instead. In `OrderDesk.csproj` change `OutputType` from `WinExe` to `Exe`: then a console opens along with the window and shows what the program prints with `Console.WriteLine`.

`OrderDesk.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

</Project>
```

`Program.cs`:

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
```

Run an example with `dotnet run`. The window stays open until it is closed; all output is visible in the console.

## The big picture

A **form** (`Form`) is a window. A **control** is everything that lies on the window: a label, a button, a text box. Both the form and the controls derive from `Control`, so they share properties: `Text`, `Size`, `Location`, `Visible`.

Windows talks to a window with **messages**: "the mouse was clicked", "repaint yourself", "close". Messages go into a queue, and the program runs a **message loop**: take the next one, pass it to the right control, wait until it is handled, take the next. It is like a call center operator with a single phone line: while one call goes on, the others wait.

```mermaid
flowchart LR
    U["user: mouse, keyboard"] --> Q["message queue"]
    OS["Windows: repaint, close"] --> Q
    Q --> L["message loop<br>Application.Run"] --> F["form and controls"] --> H["your event handlers"]
    H --> L
```

The thread that runs this loop and created the windows is called the **UI thread**.

## Program.cs explained

- `[STAThread]` puts the main thread into **STA** (single-threaded apartment) mode. It is a mode of COM, the technology behind the clipboard, drag and drop and system dialogs; without the attribute they do not work.
- `ApplicationConfiguration.Initialize()` is a method generated at build time. It enables the modern control look (visual styles), sets the text rendering method and the scaling mode for high pixel density (DPI) screens. The settings come from project properties.
- `Application.Run(new MainForm())` shows the form and starts the message loop. The method **does not return** while the main form is open.

## The first form

A form is an ordinary class. The constructor sets window properties and adds controls to the `Controls` collection: until a control is added it is not on the window.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(420, 160);

        var label = new Label { Text = "No orders yet", AutoSize = true, Location = new Point(12, 12) };
        Controls.Add(label);

        Shown += (_, _) =>
        {
            Console.WriteLine($"title:    {Text}");
            Console.WriteLine($"controls: {Controls.Count} ({Controls[0].GetType().Name})");
            Console.WriteLine($"thread:   {Thread.CurrentThread.GetApartmentState()}, message loop: {Application.MessageLoop}");
        };
    }
}
```

```text
title:    Order desk
controls: 1 (Label)
thread:   STA, message loop: True
```

- `ClientSize` is the size of the working area without the frame and title bar; `Size` would include them.
- `AutoSize = true` fits the label to its text, `Location` sets the top left corner relative to the form.
- The `Shown` event happens when the window is first displayed. At that moment the thread is in STA mode and inside the message loop: `Application.MessageLoop` is `True`.

## The form lifecycle

From creation to disappearance a form passes several stages, each with an event. The example subscribes to them and closes the window itself to show the whole path.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        Console.WriteLine($"constructor    visible={Visible}, handle={IsHandleCreated}");
        HandleCreated += (_, _) => Console.WriteLine("HandleCreated");
        Load += (_, _) => Console.WriteLine($"Load           visible={Visible}, handle={IsHandleCreated}");
        Activated += (_, _) => Console.WriteLine("Activated");
        Shown += (_, _) =>
        {
            Console.WriteLine("Shown");
            Close();
        };
        FormClosing += (_, e) => Console.WriteLine($"FormClosing    reason={e.CloseReason}");
        FormClosed += (_, _) => Console.WriteLine("FormClosed");
        Disposed += (_, _) => Console.WriteLine("Disposed");
    }
}
```

`Program.cs` differs here by two lines: the form is kept in a variable and its state is printed after `Run`.

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new MainForm();
        Application.Run(form);
        Console.WriteLine($"after Run      disposed={form.IsDisposed}");
    }
}
```

```text
constructor    visible=False, handle=False
HandleCreated
Load           visible=True, handle=True
Activated
Shown
FormClosing    reason=UserClosing
FormClosed
Disposed
after Run      disposed=True
```

- In the constructor the window does not exist yet: `visible=False`, there is no handle. A **handle** (`HWND`) is the number of a window in Windows; it is created later, before showing.
- `Load` — the handle exists, the window is about to appear. Data is usually loaded and sizes adjusted here.
- `Shown` — the window is displayed for the first time; unlike `Load` it happens once and after painting.
- `Close()` raises `FormClosing` (still cancelable) and then `FormClosed`. The reason `UserClosing` means the user or code asked for the close through `Close`.
- The closed main form is disposed (`Disposed`), the message loop ends and `Run` returns. Such a form cannot be used any more.

## Why a window "freezes"

The message loop takes the next message only after a handler has returned. A long handler stops everything: the window is not repainted, cannot be moved, timers are silent.

`MainForm.cs`:

```csharp
using System.Diagnostics;

namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            var ticks = 0;
            var timer = new System.Windows.Forms.Timer { Interval = 50 };
            timer.Tick += (_, _) => ticks++;
            timer.Start();

            Thread.Sleep(500);
            Console.WriteLine($"after blocking the UI thread: ticks={ticks}");

            BeginInvoke(() => Console.WriteLine("queued action runs after the handler"));
            Console.WriteLine("handler finished");
        };
    }
}
```

```text
after blocking the UI thread: ticks=0
handler finished
queued action runs after the handler
```

- The timer should have fired about ten times in 500 ms but did not fire once: its messages were waiting in the queue.
- `BeginInvoke` puts an action into the same queue, so it ran only after the handler ended.
Long work is moved off the UI thread with `async`/`await` — the subject of module [10 · Threading and async](../10-threading-and-async/basics.en.md).

## When to use

✅ WinForms fits internal tools and line-of-business programs for Windows: input forms, tables, work with devices; maintaining a large existing codebase; when development speed matters more than an unusual design.

❌ It does not fit Linux and macOS (use Avalonia or the web there), richly styled and animated interfaces (prefer [WPF](../../../wpf/overview.en.md) or the web) and an application that must open in a browser ([Blazor](../../../blazor/overview.en.md)).

| Criterion | WinForms | [WPF](../../../wpf/overview.en.md) | Web application |
|---|---|---|---|
| how a window is described | code and designer | XAML markup | HTML and CSS |
| restyling | limited | templates change everything | full |
| entry threshold | low | medium | medium |
| runs on | Windows | Windows | any browser |

## Try it yourself

<details><summary>Subscribe to <code>Shown</code> once more in the lifecycle example. How many times is the line printed?</summary>

Twice: the event has two handlers, called in subscription order. But the second one runs after `Close()` from the first.

</details>

<details><summary>Remove <code>Controls.Add(label)</code>. What does the first example print?</summary>

An `ArgumentOutOfRangeException` at `Controls[0]`: the collection is empty. The WinForms unhandled exception handler reports it. The label exists as an object but is not on the window.

</details>

<details><summary>Replace <code>Thread.Sleep(500)</code> with <code>await Task.Delay(500)</code> in an async handler. How many ticks?</summary>

About ten (8 in a check run): `await` releases the thread, the message loop runs, the timer ticks. The handler is declared as `Shown += async (_, _) => …`.

</details>

## Beginner mistakes

- ❌ Long work in a handler → ✅ `async`/`await`, so the message loop keeps running.
- ❌ Expecting code after `Application.Run` to run while the window is open → ✅ put initialization into the constructor or `Load`.
- ❌ Creating a control and not adding it to `Controls` → ✅ always add it.
- ❌ Showing a closed form again → ✅ create a new object.

## Summary

- A form is a class; controls are added to its `Controls` collection.
- `Application.Run` shows the main form and runs the message loop until it closes.
- Handlers run one at a time on the UI thread; a long handler freezes the window.
- The order of life: constructor → `Load` → `Shown` → `FormClosing` → `FormClosed` → `Disposed`.

**Next:** there is a window but it does nothing. Which controls exist and how to react to the user — [02 · Controls and events](../02-controls-and-events/basics.en.md).

## Related materials

- [WPF: first app](../../../wpf/modules/01-first-app/basics.en.md) — the same message loop under another name
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Windows Forms overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/)
- [ApplicationConfiguration](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net60)
- [Order of events in Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/order-of-events-in-windows-forms)

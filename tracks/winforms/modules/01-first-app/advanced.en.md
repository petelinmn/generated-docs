---
title: "First app: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First app: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Canceling a close

While data is unsaved, a close is canceled: `FormClosing` and the `OnFormClosing` method get an argument with a `Cancel` property. In your own form class overriding the method is handier than subscribing to your own event.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private bool _unsaved = true;

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Close();
            Console.WriteLine($"after first Close: visible={Visible}");
            _unsaved = false;
            Close();
        };
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        e.Cancel = _unsaved;
        Console.WriteLine($"OnFormClosing: reason={e.CloseReason}, cancel={e.Cancel}");
    }
}
```

```text
OnFormClosing: reason=UserClosing, cancel=True
after first Close: visible=True
OnFormClosing: reason=UserClosing, cancel=False
```

- `base.OnFormClosing(e)` is required: it raises the event for outside subscribers.
- `CloseReason` tells who is closing: the user, the task manager, a Windows session ending (`WindowsShutDown`). Do not cancel a close on session end unless you really must.

## Several windows and ApplicationContext

`Application.Run(form)` ends together with that form. If an application must live while **any** of its windows is open, or start with no window at all (a tray icon), pass an `ApplicationContext`: it decides when to call `ExitThread`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm(string title)
    {
        Text = title;
        Shown += (_, _) => Close();
        FormClosed += (_, _) => Console.WriteLine($"{Text} closed");
    }
}

public class DeskContext : ApplicationContext
{
    private int _open;

    public DeskContext()
    {
        foreach (var title in new[] { "Orders", "Customers" })
        {
            var form = new MainForm(title);
            form.FormClosed += (_, _) =>
            {
                if (--_open == 0)
                {
                    Console.WriteLine("last window closed, leaving the message loop");
                    ExitThread();
                }
            };
            _open++;
            form.Show();
        }
    }
}
```

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new DeskContext());
        Console.WriteLine("Run returned");
    }
}
```

```text
Orders closed
Customers closed
last window closed, leaving the message loop
Run returned
```

## Unhandled exceptions

An exception from an event handler does not kill the application at once: WinForms catches it in the message loop and by default shows a dialog offering to continue. `Application.ThreadException` sets your own behavior.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var save = new Button { Text = "Save", Location = new Point(12, 12) };
        save.Click += (_, _) => throw new InvalidOperationException("Disk is full");
        Controls.Add(save);

        Shown += (_, _) =>
        {
            save.PerformClick();
            Console.WriteLine($"still running: {Visible}");
        };
    }
}
```

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) =>
            Console.WriteLine($"ThreadException: {e.Exception.Message}");
        Application.Run(new MainForm());
    }
}
```

```text
ThreadException: Disk is full
```

- The `still running` line was not printed: the exception interrupted the rest of the `Shown` handler.
- The application keeps running but its state may be broken. For an unknown error it is safer to log it and exit.
- `ThreadException` concerns UI threads only. For the others there is `AppDomain.CurrentDomain.UnhandledException`, for forgotten tasks `TaskScheduler.UnobservedTaskException`.

## Startup settings in the project

`ApplicationConfiguration.Initialize()` is built from project properties:

```xml
<PropertyGroup>
  <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
  <ApplicationVisualStyles>true</ApplicationVisualStyles>
  <ApplicationUseCompatibleTextRendering>false</ApplicationUseCompatibleTextRendering>
  <ApplicationDefaultFont>Segoe UI, 10pt</ApplicationDefaultFont>
</PropertyGroup>
```

By default the DPI mode is `SystemAware` and visual styles are on. Since .NET 10 dark mode is enabled by calling `Application.SetColorMode(SystemColorMode.Dark)` (or `System`) before any window is created.

## Best practices

- The constructor only assembles the window; load data in `Load` or `Shown`.
- Wrap startup handlers that `await` in `try/catch`.
- Configure unhandled exception handlers in `Main` before `Run`.

## Common mistakes

- ❌ `Environment.Exit` instead of `Close` — closing events do not arrive.
- ❌ Hiding the main form and assuming the application exited.
- ❌ Swallowing exceptions in `ThreadException`.

## Comparison with other tracks

In [WPF](../../../wpf/modules/01-first-app/advanced.en.md) `ShutdownMode` decides when an application ends, in WinForms the main form or an `ApplicationContext`.

## Related materials

- [05 · Forms and dialogs](../05-forms-and-dialogs/advanced.en.md)

## Sources

- [ApplicationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.applicationcontext)
- [Application.ThreadException](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.application.threadexception)
- [What's new in Windows Forms for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)

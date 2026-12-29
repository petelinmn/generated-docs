---
title: "Testing: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Asynchronous operations

A handler with `await` returns to the UI thread through the message queue. Without a message loop the continuation never runs, so the helper calls `Application.Run`. Instead of delays the test controls completion with a `TaskCompletionSource`.

`Tests.cs`:

```csharp
using System.Runtime.ExceptionServices;
using Xunit;

namespace OrderDesk.Tests;

public static class Sta
{
    // Runs an async test on an STA thread with a real message loop, so await comes back to it.
    public static void RunAsync(Func<Task> test)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            var context = new ApplicationContext();
            SynchronizationContext.Current!.Post(async _ =>
            {
                try { await test(); }
                catch (Exception e) { failure = ExceptionDispatchInfo.Capture(e); }
                finally { context.ExitThread(); }
            }, null);
            Application.Run(context);
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "the UI test hung");
        failure?.Throw();
    }
}

public sealed class ImportForm : Form
{
    public readonly Button Import = new() { Name = "import", Text = "&Import" };
    public readonly Label Status = new();
    public Task Loading { get; private set; } = Task.CompletedTask;

    public ImportForm(Func<Task<int>> load)
    {
        Controls.AddRange(Import, Status);
        Import.Click += (_, _) => Loading = LoadAsync(load);
    }

    private async Task LoadAsync(Func<Task<int>> load)
    {
        Import.Enabled = false;
        try { Status.Text = $"orders: {await load()}"; }
        finally { Import.Enabled = true; }
    }
}

public class ImportFormTests
{
    [Fact]
    public void Button_is_disabled_while_loading() => Sta.RunAsync(async () =>
    {
        var gate = new TaskCompletionSource<int>();
        using var form = new ImportForm(() => gate.Task) { ShowInTaskbar = false };
        form.Show();

        form.Import.PerformClick();
        Assert.False(form.Import.Enabled);

        gate.SetResult(3);
        await form.Loading;

        Assert.True(form.Import.Enabled);
        Assert.Equal("orders: 3", form.Status.Text);
    });

    [Fact]
    public void Controls_are_accessible() => Sta.RunAsync(() =>
    {
        using var form = new ImportForm(() => Task.FromResult(0)) { ShowInTaskbar = false };
        form.Show();

        Assert.Same(form.Import, form.Controls.Find("import", true).Single());
        Assert.Equal("Import", form.Import.AccessibilityObject.Name);
        return Task.CompletedTask;
    });
}
```

```text
OrderDesk.Tests  Total: 2, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0
```

- The test sees the intermediate state "button disabled" because it decides when loading ends.
- The handler keeps the task in `Loading`: an `async void` cannot be awaited.
- `Join` with a timeout turns a hang into a clear failure.
- `AccessibilityObject.Name` is the name screen readers and UI Automation find the control by; the `&` is not part of it.

## Tests through UI Automation

An end-to-end test starts the `.exe` and drives the window through UI Automation: the FlaUI library or Appium with a Windows driver. Controls are found by `Name` (it becomes the AutomationId) and accessible name. It needs a machine with an unlocked desktop.

## Best practices

- A pyramid: many logic tests, few window tests.
- Give controls a `Name`.
- Hide dialogs and `MessageBox` behind an interface, or a test hangs.
- Do not depend on the machine's theme, DPI or language.

## Common mistakes

- ❌ A modal window inside a test.
- ❌ A shared static object between tests.
- ❌ Asserting exact control sizes.

## Comparison with other tracks

WPF control tests also need STA and a dispatcher; web applications are tested with browser tools without this constraint.

## Related materials

- [10 · Threading and async](../10-threading-and-async/expert.en.md)

## Sources

- [UI Automation overview](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-overview)
- [FlaUI](https://github.com/FlaUI/FlaUI)

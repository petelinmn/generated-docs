---
title: "Migration and interop: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Migration and interop: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [10 · Threading and async](../10-threading-and-async/basics.en.md) · **Time:** ~45 min

## What this module is about

A barcode scanner and a neighboring warehouse program talk to **OrderDesk** with Windows messages. WinForms has no event for that. After this module you can call a Windows function from C# and receive your own message in a form.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation). The `LibraryImport` attribute needs `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` in `.csproj`.

## How the call works

**P/Invoke** is declaring in C# a function from a native DLL: .NET converts the parameters. A **window message** is a number plus two values that Windows puts into a window's queue; every message passes through the `WndProc` method.

```mermaid
flowchart LR
    O["another program"] -->|PostMessage| Q["message queue"] --> L["message loop"] --> W["MainForm.WndProc"]
```

Like a mailbox with a flat number: a letter is dropped from outside and the owner reads it when they get to it.

`MainForm.cs`:

```csharp
using System.Runtime.InteropServices;

namespace OrderDesk;

public partial class MainForm : Form
{
    [LibraryImport("user32.dll", EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessage(string name);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll")]
    private static partial int GetWindowTextLengthW(IntPtr window);

    private readonly uint _newOrder = RegisterWindowMessage("OrderDesk.NewOrder");

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Console.WriteLine($"registered message id in range: {_newOrder is >= 0xC000 and <= 0xFFFF}");
            Console.WriteLine($"title length from Win32: {GetWindowTextLengthW(Handle)}");
            Console.WriteLine($"posted: {PostMessage(Handle, _newOrder, 42, 0)}");
            Console.WriteLine("after PostMessage");
        };
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == (int)_newOrder)
        {
            Console.WriteLine($"WndProc: new order {m.WParam}");
            return;
        }
        base.WndProc(ref m);
    }
}
```

```text
registered message id in range: True
title length from Win32: 10
posted: True
after PostMessage
WndProc: new order 42
```

- `LibraryImport` is a source generator: parameter conversion is visible at compile time. The older way is `DllImport`.
- `RegisterWindowMessage` returns a number in `0xC000–0xFFFF`, the same for every program that names the same string.
- `PostMessage` only queues the message: "after PostMessage" was printed before `WndProc` ran.
- Our message is handled without calling `base`; all others must go to `base.WndProc`.

## When to use

| Task | First | If not enough |
|---|---|---|
| window behavior | `Form` properties | `CreateParams`, `WndProc` |
| shortcuts | `ShortcutKeys`, `ProcessCmdKey` | a global `RegisterHotKey` |
| exchange between programs | files, named pipes, HTTP | window messages |

## Try it yourself

<details><summary>Replace <code>PostMessage</code> with <code>SendMessage</code>. What changes in line order?</summary>

The <code>WndProc</code> line comes first: <code>SendMessage</code> waits for processing.

</details>

<details><summary>Remove the <code>base.WndProc</code> call. What happens to the window?</summary>

It stops painting and reacting: all system messages are lost and the window may not even be created.

</details>

## Beginner mistakes

- ❌ Heavy work in `WndProc` → ✅ hand it off and return.
- ❌ `int` instead of `IntPtr` for handles → ✅ `IntPtr`/`nint`.
- ❌ A made-up message number → ✅ `RegisterWindowMessage`.

## Summary

- P/Invoke opens up Windows functions.
- `WndProc` is where messages are visible.
- Register your own message by name.
- Pass everything else to `base`.

**Next:** the track is complete. Good continuations are [WPF](../../../wpf/overview.en.md) and [software design](../../../software-design/overview.en.md).

## Related materials

- [01 · First app](../01-first-app/expert.en.md)

## Sources

- [P/Invoke source generation](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/pinvoke-source-generation)
- [Control.WndProc](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.wndproc)

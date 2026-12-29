---
title: "Migration and interop: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Migration and interop: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The handle and its recreation

A window handle is created lazily and may be recreated when some properties change. So registrations tied to an `HWND` (hotkeys, notifications) are made in `OnHandleCreated` and removed in `OnHandleDestroyed`.

```mermaid
flowchart LR
    C["OnHandleCreated: register"] --> U["use"] --> D["OnHandleDestroyed: unregister"] -->|recreate| C
```

## Reference

| Tool | For |
|---|---|
| `WndProc` | messages of one window |
| `IMessageFilter` + `Application.AddMessageFilter` | posted messages of the whole thread |
| `CreateParams` | window styles |
| `NativeWindow` | subclass or own a window without a control |
| `ElementHost` | WPF in WinForms |
| `AxHost` | ActiveX |

| Changed compared with .NET Framework | Replacement |
|---|---|
| `DataGrid` | `DataGridView` |
| `MainMenu`, `ContextMenu` | `MenuStrip`, `ContextMenuStrip` |
| `ToolBar`, `StatusBar` | `ToolStrip`, `StatusStrip` |
| `BinaryFormatter` | `System.Text.Json` |

## Pitfalls

1. A forgotten `base.WndProc` breaks the window.
2. `IMessageFilter` does not see messages delivered with `SendMessage`.
3. A handle may change.
4. `PostMessage` cannot pass pointers between processes.
5. Messages from a lower-privileged program are blocked by the system (UIPI).
6. 32-bit ActiveX needs an `x86` build.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `LibraryImport` | checked at compile time, AOT friendly | needs `AllowUnsafeBlocks` |
| `DllImport` | simple | marshalling generated at run time |
| a hybrid with WPF | gradual migration | two stacks in one application |

## Code review checklist

- `base.WndProc` is called for other messages.
- P/Invoke parameter types match Win32.
- `HWND` registrations survive recreation.
- External data is validated.
- No `BinaryFormatter` leftovers.

## Interview questions

**1. What is P/Invoke?**

<details><summary>Answer</summary>

A mechanism for calling native library functions from .NET.

</details>

**2. `SendMessage` versus `PostMessage`?**

<details><summary>Answer</summary>

The former waits for processing, the latter only queues.

</details>

**3. What is `WndProc` for?**

<details><summary>Answer</summary>

To handle messages that have no events.

</details>

**4. How do you put WPF into WinForms?**

<details><summary>Answer</summary>

`ElementHost`.

</details>

**5. Why was `BinaryFormatter` removed?**

<details><summary>Answer</summary>

It is unsafe on untrusted data.

</details>

**6. Trick: a hotkey stopped working after a form property change. Why?**

<details><summary>Answer</summary>

The handle was recreated and the registration stayed on the old one.

</details>

**7. `LibraryImport` versus `DllImport`?**

<details><summary>Answer</summary>

The former generates marshalling at compile time.

</details>

**8. Where do you start a migration?**

<details><summary>Answer</summary>

Project format, packages, incompatibility analysis.

</details>

**9. Trick: a message from a normal program does not reach one running as administrator. Why?**

<details><summary>Answer</summary>

User Interface Privilege Isolation (UIPI) blocks it.

</details>

**10. What is `IMessageFilter`?**

<details><summary>Answer</summary>

An interceptor of the whole thread's queued messages.

</details>

## Cheat sheet

```text
[LibraryImport("user32.dll", ...)] static partial ...
protected override void WndProc(ref Message m) { ...; base.WndProc(ref m); }
new ElementHost { Child = wpfElement }
```

## Related materials

- [10 · Threading and async](../10-threading-and-async/expert.en.md)

## Sources

- [IMessageFilter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.imessagefilter)
- [NativeWindow](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.nativewindow)

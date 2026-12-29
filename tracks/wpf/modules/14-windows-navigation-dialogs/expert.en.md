---
title: "Windows, navigation and dialogs: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Windows, navigation and dialogs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The window lifecycle

```mermaid
flowchart LR
    A["constructor"] --> B["SourceInitialized<br>(HWND exists)"] --> C["Loaded"] --> D["ContentRendered"] --> E["Closing"] --> F["Closed"]
```

`Activated` and `Deactivated` come when the active window changes. `SourceInitialized` is the first point where an `HWND` exists ([interop](../20-deployment-and-interop/basics.en.md)). `ContentRendered` does not fire for a window without content.

## Reference

| Property | Values and meaning |
|---|---|
| `WindowStartupLocation` | `Manual`, `CenterScreen`, `CenterOwner` |
| `WindowStyle` | `SingleBorderWindow`, `ThreeDBorderWindow`, `ToolWindow`, `None` |
| `ResizeMode` | `NoResize`, `CanMinimize`, `CanResize`, `CanResizeWithGrip` |
| `SizeToContent` | `Manual`, `Width`, `Height`, `WidthAndHeight` |
| `ShutdownMode` | `OnLastWindowClose` (default), `OnMainWindowClose`, `OnExplicitShutdown` |
| `OwnedWindows`, `Application.Windows` | window collections |

Owned windows are minimized and closed together with their owner.

## Pitfalls

1. `DialogResult` on a window opened with `Show` is an exception.
2. A closed window cannot be reopened.
3. The first window created becomes `Application.MainWindow`, even if it is a splash: set the property explicitly.
4. A `MessageBox` without an owner may end up behind a window.
5. `ShowDialog` does not block the dispatcher: timers and bindings keep working.
6. The `Frame` journal holds pages with `KeepAlive`.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| several windows | familiar desktop style | focus and owner management |
| one window with view model switching | testable | own overlay dialogs |
| `Frame`/`Page` | built-in journal | fits MVVM poorly |

## Code review checklist

- Dialogs set `Owner`.
- `IsDefault` and `IsCancel` exist.
- Data is taken only on `true`.
- View models know nothing about windows.
- `Closing` does not `await` before canceling.
- Window subscriptions to long-lived objects are removed in `Closed`.

## Interview questions

**1. `Show` vs `ShowDialog`?**

<details><summary>Answer</summary>

The latter is modal and returns a result after closing.

</details>

**2. How do you return a result from a dialog?**

<details><summary>Answer</summary>

`DialogResult` and window properties.

</details>

**3. What is `Owner` for?**

<details><summary>Answer</summary>

Z-order, centering, joint minimizing.

</details>

**4. How do you prevent closing?**

<details><summary>Answer</summary>

`Closing`, `e.Cancel = true`.

</details>

**5. Trick: does `ShowDialog` block the thread?**

<details><summary>Answer</summary>

The method does not return, but a nested dispatcher loop runs inside and the UI stays alive.

</details>

**6. When does an application exit?**

<details><summary>Answer</summary>

According to `ShutdownMode`.

</details>

**7. Dialogs in MVVM?**

<details><summary>Answer</summary>

Through a service interface.

</details>

**8. What is a `Frame`?**

<details><summary>Answer</summary>

A navigation control for `Page` with a journal.

</details>

**9. Where do you get the `HWND`?**

<details><summary>Answer</summary>

From `SourceInitialized` with `WindowInteropHelper`.

</details>

**10. Trick: why did the app not exit after the main window closed?**

<details><summary>Answer</summary>

Another window, maybe hidden, remains with `OnLastWindowClose`.

</details>

## Cheat sheet

```text
new Dialog { Owner = this }.ShowDialog() == true
IsDefault / IsCancel; Closing → e.Cancel
```

## Related materials

- [01 · First app: expert](../01-first-app/expert.en.md)

## Sources

- [Window class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window)
- [Dialog boxes overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/dialog-boxes-overview)

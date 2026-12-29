---
title: "First application"
lang: en
track: wpf
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First application

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A WPF application is an `Application` object, one or more `Window` objects and a `Dispatcher` work queue processed by one UI thread. A window is described by XAML markup and C# code. The module shows how an application starts, reacts to actions and ends, and why long work is moved off the UI thread.

## Key ideas

- The `Main` method is generated from `App.xaml`: it creates the `Application` and calls `Run`.
- A window is XAML and code-behind of one `partial` class.
- Events come in the order `Startup`, `Loaded`, `ContentRendered`, `Closing`, `Closed`, `Exit`.
- By default `ShutdownMode` ends the application after the last window closes, counting windows created but never shown.
- Only the thread that created elements may change them; from a background thread use `await` or `Dispatcher`.
- `.Result` and `.Wait()` on the UI thread cause a deadlock.

## Minimal example

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="250">
    <TextBlock Text="No orders yet" Margin="16" />
</Window>
```

## When to use and when not

- ✅ Windows-only desktop applications with complex forms and grids.
- ❌ macOS, Linux, mobile devices or a browser are needed.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | project, window, lifecycle, events, UI thread, comparison with alternatives |
| [2. Advanced](advanced.en.md) | unhandled exceptions, cancelling close, priorities, deadlocks, single instance |
| [3. Expert](expert.en.md) | generated code, threads, pitfalls, code review, interview questions |
| 4. Self-check | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 01-first-app level 5` |
| 6. Tests | not generated yet — `/learn wpf 01-first-app level 6` |

## Related materials

- Prerequisites: [OOP in C#](../../../csharp/modules/04-oop-basics/overview.en.md), [events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- Next: [02 · XAML](../02-xaml/overview.en.md)
- The same idea in other tracks: [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)

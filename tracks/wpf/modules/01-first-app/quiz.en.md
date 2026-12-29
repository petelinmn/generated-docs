---
title: "Quiz: first application"
lang: en
track: wpf
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: first application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does InitializeComponent do in a window?

- A) Shows the window
- B) Creates the objects described in XAML
- C) Starts the message loop
- D) Registers the window in the Windows registry

<details><summary>Answer</summary>

**B.** The method loads the window markup. `Show` shows the window, `Application.Run` starts the loop. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which window event can cancel closing?

- A) `Closed`
- B) `Exit`
- C) `Closing`
- D) `Deactivated`

<details><summary>Answer</summary>

**C.** `e.Cancel = true` in `Closing`. By `Closed` and `Exit` it is too late. → [Basics](basics.en.md)

</details>

## 3. 🟢 When does an application end by default?

- A) When the main window is closed
- B) When the last window is closed
- C) Only after `Shutdown`
- D) When the window is minimized

<details><summary>Answer</summary>

**B.** The default `ShutdownMode` is `OnLastWindowClose`. A is `OnMainWindowClose`, C is `OnExplicitShutdown`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What happens?

```csharp
await Task.Run(() => StatusText.Text = "3 orders");
```

<details><summary>Answer</summary>

`InvalidOperationException`: the lambda runs on a pool thread, while `StatusText` belongs to the UI thread. → [Basics](basics.en.md)

</details>

## 5. 🟢 Select all correct statements

- [ ] A) XAML and code-behind are parts of one class
- [ ] B) `Loaded` happens before the constructor
- [ ] C) After `await` in a handler the code continues on the UI thread
- [ ] D) `ShowDialog` does not block other windows

<details><summary>Answer</summary>

**A, C.** `Loaded` comes after the constructor; `ShowDialog` opens a modal window.

</details>

## 6. 🟡 What does this code print in a Loaded handler?

```csharp
Dispatcher.InvokeAsync(() => Console.WriteLine("Background"), DispatcherPriority.Background);
Dispatcher.InvokeAsync(() => Console.WriteLine("Normal"), DispatcherPriority.Normal);
Dispatcher.InvokeAsync(() => Console.WriteLine("Render"), DispatcherPriority.Render);
Console.WriteLine("Loaded handler finished");
```

<details><summary>Answer</summary>

```text
Loaded handler finished
Normal
Render
Background
```

The operations wait for the handler to end and run by priority. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug

```csharp
Loaded += (_, _) => { int n = CountOrdersAsync().Result; };
```

<details><summary>Answer</summary>

A deadlock: the continuation inside `CountOrdersAsync` waits for the UI thread. Use `async` and `await`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 A DispatcherUnhandledException handler did not set e.Handled. What happens?

- A) The exception is ignored
- B) The application terminates
- C) The window restarts
- D) The handler is called again

<details><summary>Answer</summary>

**B.** `Handled` is `false` by default, the exception stays unhandled. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 A second instance calls Shutdown(1) in OnStartup, but App.xaml has StartupUri. What happens?

- A) No window is created
- B) The window is still created before exiting
- C) A compilation error
- D) The application never exits

<details><summary>Answer</summary>

**B.** `Shutdown` queues the shutdown, and navigation to `StartupUri` follows `Startup`. Create the window in code. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Which object can be read from a background thread?

- A) Any `TextBlock`
- B) A frozen brush
- C) Any brush
- D) A window after `ConfigureAwait(false)`

<details><summary>Answer</summary>

**B.** `Freeze()` removes thread affinity. → [Expert](expert.en.md)

</details>

## 11. 🔴 The process is alive although the main window is closed. Name two possible reasons

<details><summary>Key points of a good answer</summary>

- a window created but never shown with `OnLastWindowClose`;
- `OnExplicitShutdown` without a `Shutdown` call;
- a running foreground thread.

</details>

## 12. 🔴 How do you run a window on a separate UI thread?

<details><summary>Key points of a good answer</summary>

- a new thread with `ApartmentState.STA`;
- create the window and call `Show`;
- run `Dispatcher.Run`;
- call `InvokeShutdown` when it closes.

</details>


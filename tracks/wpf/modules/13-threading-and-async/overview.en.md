---
title: "Threading and async"
lang: en
track: wpf
kind: module
doc: overview
slug: 13-threading-and-async
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The WPF interface lives on one thread with a dispatcher queue. Long work is awaited, computation goes to the pool, and background code reaches the UI through the dispatcher.

## Key ideas

- One UI thread.
- `await` returns to it.
- `.Result` deadlocks.
- `Progress<T>` and cancellation.
- Queue priorities.
- `DispatcherTimer` for the UI.

## Minimal example

```csharp
var count = await Task.Run(() => Calculate(orders));
Status.Text = $"{count}";
```

## When to use and when not

- ✅ Anything longer than an instant is asynchronous.
- ❌ `Task.Run` around async I/O.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | UI thread, async/await, progress and cancellation |
| [2. Advanced](advanced.en.md) | priorities, timers, deadlocks |
| [3. Expert](expert.en.md) | dispatcher loop, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 13-threading-and-async level 5` |
| 6. Tests | not generated yet — `/learn wpf 13-threading-and-async level 6` |

## Related materials

- Prerequisites: [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)
- Next: [14 · Windows and dialogs](../14-windows-navigation-dialogs/overview.en.md)

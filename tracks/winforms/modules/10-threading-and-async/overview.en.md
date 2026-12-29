---
title: "Threading and async"
lang: en
track: winforms
kind: module
doc: overview
slug: 10-threading-and-async
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Only the thread that created the controls may change them. Long work is moved off it with `await` and `Task.Run`, and you come back automatically after `await` or through `InvokeAsync`.

## Key ideas

- A busy UI thread is a frozen window.
- `await` in a handler comes back to the UI thread.
- I/O through `await`, computation through `Task.Run`.
- `.Result` and `.Wait()` on the UI thread lead to a hang.
- Progress with `IProgress<T>`, cancellation with `CancellationToken`.

## Minimal example

```csharp
load.Click += async (_, _) =>
{
    var total = await Task.Run(CountTotal);
    status.Text = total.ToString();
};
```

## When to use and when not

- ✅ Anything longer than a fraction of a second.
- ❌ `Task.Run` around an already asynchronous call "to make it background".

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the UI thread, `async`/`await`, `Task.Run`, `InvokeAsync` |
| [2. Advanced](advanced.en.md) | progress, cancellation, deadlock |
| [3. Expert](expert.en.md) | `SynchronizationContext`, marshalling options, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 10-threading-and-async level 5` |
| 6. Tests | not generated yet — `/learn winforms 10-threading-and-async level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)
- Next: [11 · Custom controls](../11-custom-controls/overview.en.md)

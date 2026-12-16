---
title: "Asynchrony"
lang: en
track: unity
kind: module
doc: overview
slug: 08-async
part: 2
levels: [1, 2, 3, 4]
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Asynchrony

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Coroutines** stretch an action over several frames on the main thread. **`Awaitable`** gives `async/await` with frame moments and a switch to a background thread.

## Key ideas

- A coroutine is not a thread
- `Awaitable` is pooled
- Cancellation is mandatory
- Unity APIs on the main thread
- Do not block a frame

## Minimal example

```csharp
// A model of coroutines: an iterator that the engine resumes once per frame.
var running = new List<IEnumerator<string>> { Blink("light", 2), Blink("door", 1) };
for (var frame = 1; running.Count > 0; frame++)
{
    foreach (var routine in running.ToList())
    {
        if (routine.MoveNext()) Console.WriteLine($"frame {frame}: {routine.Current}");
        else running.Remove(routine);
    }
}

static IEnumerator<string> Blink(string name, int times)
{
    for (var i = 1; i <= times; i++)
    {
        yield return $"{name} on  ({i})";     // the next line runs on the next frame
        yield return $"{name} off ({i})";
    }
}
```

```text
frame 1: light on  (1)
frame 1: door on  (1)
frame 2: light off (1)
frame 2: door off (1)
frame 3: light on  (2)
frame 4: light off (2)
```

## When you need this

- **Coroutines:** simple sequences in time.
- **Awaitable:** returning values, cancellation, background computations.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | coroutines |
| [2. Advanced](advanced.en.md) | Awaitable and cancellation |
| [3. Expert](expert.en.md) | threads, comparison, jobs |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: animation and audio](../09-animation-and-audio/overview.en.md)
- [DOTS and the Job System](../14-dots/overview.en.md)
- [Operating systems: threads](../../../operating-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)

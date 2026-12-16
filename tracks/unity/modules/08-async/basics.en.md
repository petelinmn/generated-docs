---
title: "Asynchrony: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Asynchrony: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md), [C#: async/await](../../../csharp/overview.en.md) · **Time:** ~3 h

The module is about waiting without blocking a frame and about cancellation. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Coroutines

```csharp
void Start() => StartCoroutine(Fade());

IEnumerator Fade()
{
    for (float a = 1f; a > 0f; a -= Time.deltaTime)
    {
        SetAlpha(a);
        yield return null;                    // next frame
    }
}
```

A model of how the engine continues an iterator:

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

A coroutine does not start a thread: everything runs in turn on the main one.

## What to remember

- A coroutine is not a thread
- `Awaitable` is pooled
- Cancellation is mandatory
- Unity APIs on the main thread
- Do not block a frame

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Awaitable](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/awaitable)
- [Unity: destroyCancellationToken](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/destroycancellationtoken)
- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)

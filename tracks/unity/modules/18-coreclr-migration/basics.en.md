---
title: "Moving to CoreCLR: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Moving to CoreCLR: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md), [C#](../../../csharp/overview.en.md) · **Time:** ~2 h

The module is about what to check in your project. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## What changes

| Now (Mono) | CoreCLR |
|---|---|
| the domain is reloaded, statics are cleared | there is no domain reload |
| the Boehm collector | the .NET garbage collector |
| an old .NET profile | modern libraries |

> ⚠️ Verify: the dates and details of Unity 7 go by the official announcements at the time of reading; the language, profile and APIs may change.

## Statics

```csharp
// Why statics matter without a domain reload: state and subscriptions survive the next run.
Play("run 1");
Play("run 2");
Game.Reset();
Play("run 3 after reset");

void Play(string name)
{
    Game.Scored += points => { };                 // a subscription made on every start
    Game.Score += 10;
    Console.WriteLine($"{name,-18} score {Game.Score}, subscribers {Game.Count}");
}

static class Game
{
    public static int Score;
    public static event Action<int>? Scored;
    public static int Count => Scored?.GetInvocationList().Length ?? 0;
    public static void Reset() { Score = 0; Scored = null; }
}
```

```text
run 1              score 10, subscribers 1
run 2              score 20, subscribers 2
run 3 after reset  score 10, subscribers 1
```

Without a reset the score and subscriptions accumulate from run to run.

## What to remember

- Unity is moving to CoreCLR
- Statics are not reset by themselves
- Subscriptions and threads hold code
- The GC differs
- One can prepare now

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity 6.7 LTS is now available](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity: Enter Play mode without domain reload](https://docs.unity3d.com/6000.5/Documentation/Manual/domain-reloading.html)
- [.NET: AssemblyLoadContext unloadability](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)

---
title: "Moving to CoreCLR"
lang: en
track: unity
kind: module
doc: overview
slug: 18-coreclr-migration
part: 3
levels: [1, 2, 3, 4]
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Moving to CoreCLR

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Unity 6.7 LTS lays the ground for the move to **CoreCLR**, the modern .NET runtime; **Unity 7** is expected in early 2027. The main change for code: there will be no **domain reload**, and static state is not reset by itself.

## Key ideas

- Unity is moving to CoreCLR
- Statics are not reset by themselves
- Subscriptions and threads hold code
- The GC differs
- One can prepare now

## Minimal example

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

## When you need this

- **Now:** write new code without relying on a domain reload.
- **The move:** after checking plugins and tests.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | what changes, statics |
| [2. Advanced](advanced.en.md) | preparation and code unloading |
| [3. Expert](expert.en.md) | contexts, GC, a plan |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Build and CI](../17-build-and-ci/overview.en.md)
- [Performance: GC](../13-performance/overview.en.md)
- [C# and .NET](../../../csharp/overview.en.md)
- [Compilers and JIT](../../../compilers/overview.en.md)
- [Track glossary](../../glossary.en.md)

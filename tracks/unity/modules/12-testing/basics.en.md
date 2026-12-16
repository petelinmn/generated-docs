---
title: "Testing: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Data and architecture](../07-data-and-architecture/overview.en.md), [Testing](../../../testing/overview.en.md) · **Time:** ~3 h

The module is about the kinds of tests and code that is convenient to check. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Two modes

| | EditMode | PlayMode |
|---|---|---|
| where | in the editor | in the game loop |
| for what | rules, computations, tools | physics, coroutines, interaction |
| speed | fast | slower |

```csharp
using NUnit.Framework;

public class CooldownTests
{
    [Test]
    public void SecondUseTooEarlyIsRefused()
    {
        var cooldown = new Cooldown(0.5f);
        Assert.IsTrue(cooldown.TryUse(1.0f));
        Assert.IsFalse(cooldown.TryUse(1.2f));
    }
}
```

Test code lives in a separate assembly (`.asmdef`) with a reference to the test framework.

## What to remember

- Logic goes to EditMode
- Time and chance are passed in
- Isolate tests
- Without `-quit`
- Tests in CI

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Test Framework command line reference](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
- [Unity: Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest)
- [NUnit](https://docs.nunit.org/)

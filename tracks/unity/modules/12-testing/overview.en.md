---
title: "Testing"
lang: en
track: unity
kind: module
doc: overview
slug: 12-testing
part: 2
levels: [1, 2, 3, 4]
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The **Unity Test Framework** based on NUnit runs **EditMode** tests (logic without the game loop) and **PlayMode** tests (in the running game).

## Key ideas

- Logic goes to EditMode
- Time and chance are passed in
- Isolate tests
- Without `-quit`
- Tests in CI

## Minimal example

```csharp
// A model of testable game code: rules take time and randomness as inputs.
var weapon = new Weapon(cooldown: 0.5, roll: () => 0.05);   // the "random" value is fixed
Check("first shot fires", weapon.TryFire(now: 1.0) == Shot.Critical);
Check("too early is refused", weapon.TryFire(now: 1.2) == Shot.None);
Check("after the cooldown fires", weapon.TryFire(now: 1.5) != Shot.None);

var normal = new Weapon(cooldown: 0.5, roll: () => 0.90);
Check("high roll is a normal hit", normal.TryFire(now: 0) == Shot.Normal);

static void Check(string name, bool ok) => Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}");

enum Shot { None, Normal, Critical }

class Weapon(double cooldown, Func<double> roll)
{
    private double _readyAt;
    public Shot TryFire(double now)
    {
        if (now < _readyAt) return Shot.None;
        _readyAt = now + cooldown;
        return roll() < 0.1 ? Shot.Critical : Shot.Normal;
    }
}
```

```text
PASS  first shot fires
PASS  too early is refused
PASS  after the cooldown fires
PASS  high roll is a normal hit
```

## When you need this

- **Needed:** game rules, tools, regressions.
- **Does not replace:** playtesting of the feel.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | modes and the first test |
| [2. Advanced](advanced.en.md) | testable code, PlayMode, CI |
| [3. Expert](expert.en.md) | filters, flakiness |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Build and CI](../17-build-and-ci/overview.en.md)
- [Testing](../../../testing/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)

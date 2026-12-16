---
title: "Testing: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Testing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Code that can be checked

Time and randomness are passed as parameters:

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

This is a plain C# model: in Unity the same checks are written with NUnit attributes.

## PlayMode

```csharp
using System.Collections;
using UnityEngine.TestTools;

[UnityTest]
public IEnumerator BulletIsDestroyedAfterLifetime()
{
    var bullet = new GameObject().AddComponent<Bullet>();
    yield return new WaitForSeconds(3.1f);
    Assert.IsTrue(bullet == null);
}
```

`[UnityTest]` allows waiting for frames; `[SetUp]` and `[TearDown]` create and remove objects.

## The command line

```bash
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml
```

**Do not add `-quit`**: the editor closes before the tests finish.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Test Framework command line reference](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
- [Unity: Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest)
- [NUnit](https://docs.nunit.org/)

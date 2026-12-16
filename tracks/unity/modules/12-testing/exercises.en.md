---
title: "Exercises: testing"
lang: en
track: unity
kind: module
doc: exercises
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
status: draft
updated: 2026-12-16
---

# Exercises: testing

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. TestCase

Check damage for several values.

<details><summary>Hint</summary>

`[TestCase]`.

</details>

<details><summary>Solution</summary>

```csharp
[TestCase(100, 30, 70)]
[TestCase(20, 30, 0)]
public void Damage(int hp, int hit, int expected) =>
    Assert.AreEqual(expected, Math.Max(hp - hit, 0));
```

</details>

## 2. A time interface

Remove `Time.time` from a rule.

<details><summary>Hint</summary>

An interface.

</details>

<details><summary>Solution</summary>

```csharp
public interface IClock { float Now { get; } }
```

</details>

## 3. CI

Write the command for PlayMode tests.

<details><summary>Hint</summary>

`-testPlatform`.

</details>

<details><summary>Solution</summary>

```bash
Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults play.xml
```

</details>

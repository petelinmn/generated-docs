---
title: "Exercises: scripting and the life cycle"
lang: en
track: unity
kind: module
doc: exercises
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
status: draft
updated: 2026-12-16
---

# Exercises: scripting and the life cycle

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Pause

How to pause the game and animate the menu?

<details><summary>Hint</summary>

`timeScale`.

</details>

<details><summary>Solution</summary>

`Time.timeScale = 0;` and move the menu with `Time.unscaledDeltaTime`.

</details>

## 2. A subscription

Subscribe to an event without a leak.

<details><summary>Hint</summary>

A pair of methods.

</details>

<details><summary>Solution</summary>

```csharp
void OnEnable() => health.Died += OnDied;
void OnDisable() => health.Died -= OnDied;
```

</details>

## 3. A counter

How many `FixedUpdate` per second with a 0.02 step?

<details><summary>Hint</summary>

Division.

</details>

<details><summary>Solution</summary>

50, independent of fps (while frames do not hit the cap).

</details>

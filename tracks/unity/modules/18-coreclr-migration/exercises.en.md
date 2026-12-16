---
title: "Exercises: moving to CoreCLR"
lang: en
track: unity
kind: module
doc: exercises
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
status: draft
updated: 2026-12-16
---

# Exercises: moving to CoreCLR

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A reset

Reset a static list at start.

<details><summary>Hint</summary>

A load attribute.

</details>

<details><summary>Solution</summary>

```csharp
static readonly List<Enemy> All = new();

[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void Reset() => All.Clear();
```

</details>

## 2. A thread

Stop a background task on exit.

<details><summary>Hint</summary>

A token.

</details>

<details><summary>Solution</summary>

```csharp
Application.quitting += () => _cts.Cancel();
```
In the editor also react to leaving Play.

</details>

## 3. An audit

What to look for first in a project?

<details><summary>Hint</summary>

Statics.

</details>

<details><summary>Solution</summary>

Mutable static fields, static events, singletons, background threads and timers.

</details>

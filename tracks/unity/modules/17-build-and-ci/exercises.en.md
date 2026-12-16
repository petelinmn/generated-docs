---
title: "Exercises: build and CI"
lang: en
track: unity
kind: module
doc: exercises
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
status: draft
updated: 2026-12-16
---

# Exercises: build and CI

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. An argument

Read `-version` in the script.

<details><summary>Hint</summary>

`GetCommandLineArgs`.

</details>

<details><summary>Solution</summary>

```csharp
var args = System.Environment.GetCommandLineArgs();
var i = System.Array.IndexOf(args, "-version");
if (i >= 0) PlayerSettings.bundleVersion = args[i + 1];
```

</details>

## 2. Keep a type

Protect a type from stripping.

<details><summary>Hint</summary>

`[Preserve]`.

</details>

<details><summary>Solution</summary>

```csharp
[UnityEngine.Scripting.Preserve]
public class SaveData { }
```

</details>

## 3. A pipeline

What are a game's CI stages?

<details><summary>Hint</summary>

The order.

</details>

<details><summary>Solution</summary>

Checks, EditMode tests, PlayMode tests, platform builds, publishing artifacts.

</details>

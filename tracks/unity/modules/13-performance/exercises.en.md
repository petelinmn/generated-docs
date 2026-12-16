---
title: "Exercises: performance"
lang: en
track: unity
kind: module
doc: exercises
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
status: draft
updated: 2026-12-16
---

# Exercises: performance

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A marker

Mark a section for the Profiler.

<details><summary>Hint</summary>

`ProfilerMarker`.

</details>

<details><summary>Solution</summary>

```csharp
static readonly ProfilerMarker Ai = new("AI.Think");
using (Ai.Auto()) Think();
```

</details>

## 2. In turns

Update 1000 enemies, 100 per frame.

<details><summary>Hint</summary>

An index.

</details>

<details><summary>Solution</summary>

```csharp
for (var i = 0; i < 100; i++)
{
    enemies[_next].Think();
    _next = (_next + 1) % enemies.Count;
}
```

</details>

## 3. A calculation

If a frame is 25 ms, what is the rate?

<details><summary>Hint</summary>

1000 / 25.

</details>

<details><summary>Solution</summary>

40 fps.

</details>

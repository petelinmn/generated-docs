---
title: "Exercises: continuous profiling"
lang: en
track: observability
kind: module
doc: exercises
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
status: draft
updated: 2026-12-16
---

# Exercises: continuous profiling

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Time

Compare the time of both functions.

<details><summary>Hint</summary>

`timeit`.

</details>

<details><summary>Solution</summary>

```python
import timeit
print(timeit.timeit(lambda: find_duplicates_slow(names), number=3))
```
The figures depend on the machine; the ratio is large.

</details>

## 2. A cache limit

How to limit the cache of `memory.py`?

<details><summary>Hint</summary>

LRU.

</details>

<details><summary>Solution</summary>

`functools.lru_cache(maxsize=...)` for functions or an `OrderedDict` removing old entries.

</details>

## 3. .NET

Set the capacity of `StringBuilder`.

<details><summary>Hint</summary>

The constructor.

</details>

<details><summary>Solution</summary>

```csharp
var b = new StringBuilder(5_000);
```

</details>

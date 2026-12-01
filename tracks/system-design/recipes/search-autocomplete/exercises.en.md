---
title: "Exercises: autocomplete"
lang: en
track: system-design
kind: recipe
doc: exercises
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Exercises: autocomplete

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟡 Choosing a shard

**Task:** given sorted upper bounds, find a prefix's shard.

<details><summary>Solution</summary>

```csharp
// Exercise 1: route by the first letters, using ranges chosen from real traffic.
public static int Shard(string prefix, IReadOnlyList<string> upperBounds)
{
    for (var i = 0; i < upperBounds.Count; i++)
        if (string.CompareOrdinal(prefix, upperBounds[i]) < 0) return i;
    return upperBounds.Count;
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 2. 🟢 Is a request needed

**Task:** account for a minimum length and a typing pause.

<details><summary>Solution</summary>

```csharp
// Exercise 2: does the client need a request at all?
public static bool ShouldQuery(string text, TimeSpan sinceLastKey, int minLength, TimeSpan pause) =>
    text.Trim().Length >= minLength && sinceLastKey >= pause;
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 3. 🟡 Top-K

**Task:** the `k` heaviest without a full sort.

<details><summary>Hint</summary>

A heap of size `k`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 3: the k heaviest items without sorting everything.
public static IReadOnlyList<string> TopK(IEnumerable<(string Text, long Weight)> items, int k)
{
    var heap = new PriorityQueue<string, long>();
    foreach (var (text, weight) in items)
    {
        heap.Enqueue(text, weight);
        if (heap.Count > k) heap.Dequeue();   // drop the lightest
    }
    var result = new List<string>(heap.Count);
    while (heap.TryDequeue(out var text, out _)) result.Add(text);
    result.Reverse();
    return result;
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

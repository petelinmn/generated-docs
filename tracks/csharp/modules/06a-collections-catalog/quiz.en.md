---
title: "Quiz: .NET collections catalog"
lang: en
track: csharp
kind: module
doc: quiz
slug: 06a-collections-catalog
part: 1
tags: [collections, dictionary, priority-queue, immutable-collections, frozen-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: .NET collections catalog

🌐 [Русский](quiz.ru.md) · **English**

> Marks: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 You need to check quickly whether an identifier has been seen already. Which collection?

- A. `List<string>` and `Contains`
- B. `HashSet<string>`
- C. `SortedList<string, bool>`
- D. `Queue<string>`

<details><summary>Answer</summary>

**B.** `HashSet<T>.Add` returns `false` if the item is already there — the check and the addition in one O(1) lookup. `List.Contains` is O(n), which becomes O(n²) in a loop. `SortedList` has O(log n) lookup and O(n) insertion. `Queue` cannot search fast. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which collections guarantee an enumeration order? (several answers)

- A. `Dictionary<TKey, TValue>`
- B. `OrderedDictionary<TKey, TValue>`
- C. `SortedDictionary<TKey, TValue>`
- D. `HashSet<T>`
- E. `List<T>`

<details><summary>Answer</summary>

**B, C, E.** `OrderedDictionary` — insertion order, `SortedDictionary` — key order, `List` — index order. `Dictionary` and `HashSet` do not guarantee an order: after a removal a new item takes the freed slot. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `Dequeue` of a `PriorityQueue<string, int>` return after `Enqueue("x", 5)`, `Enqueue("y", 1)`, `Enqueue("z", 3)`?

<details><summary>Answer</summary>

`"y"`. It is a min-heap: the item with the **smallest** priority comes out first. For the reverse order pass a comparer, for example `Comparer<int>.Create((a, b) => b.CompareTo(a))`. → [Basics](basics.en.md)

</details>

## 4. 🟢 How does `FrozenDictionary` differ from `ImmutableDictionary`?

<details><summary>Answer</summary>

Neither can be changed. `ImmutableDictionary` can create **new versions** (`Add`, `SetItem`) in O(log n), but reads slower than a plain dictionary. `FrozenDictionary` creates no versions at all, but is optimized for reads: expensive creation, faster lookups than `Dictionary`. → [Basics](basics.en.md)

</details>

## 5. 🟢 What does the code print?

```csharp
var stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(3);
Console.WriteLine(string.Join(",", stack));
```

<details><summary>Answer</summary>

`3,2,1`. A stack is enumerated from the top — in the order the items would come out with `Pop`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Find the problem

```csharp
if (counts.ContainsKey(word))
    counts[word] = counts[word] + 1;
else
    counts.Add(word, 1);
```

<details><summary>Answer</summary>

The code works, but it looks the key up three times. One lookup: `CollectionsMarshal.GetValueRefOrAddDefault(counts, word, out _)++` or at least `counts[word] = counts.GetValueOrDefault(word) + 1` (two lookups). Another possible comment — there is no `StringComparer` if words must be compared case-insensitively. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Eight threads call `cache.GetOrAdd("k", Load)` at the same time on an empty `ConcurrentDictionary`. How many times can `Load` run?

- A. Exactly 1
- B. From 1 to 8
- C. Exactly 8
- D. 0 — the factory is lazy

<details><summary>Answer</summary>

**B.** The factory runs outside the lock: each thread that missed the key may call it, but only one value gets into the dictionary. The experiment gave 8. Exactly one call is given by `ConcurrentDictionary<K, Lazy<V>>`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 When is `SortedList<TKey, TValue>` better than `SortedDictionary<TKey, TValue>`?

<details><summary>Answer</summary>

When the data is loaded once (preferably already sorted) and then mostly read: two arrays take less memory, enumerate faster and give access by position (`GetKeyAtIndex`). With frequent insertions at random positions `SortedList` loses: insertion is O(n). → [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you implement Dijkstra's algorithm with `PriorityQueue` without a "decrease key" operation?

<details><summary>Answer</summary>

When a distance improves, enqueue the vertex again with the new priority, and on dequeue skip the entry if its priority is greater than the already known distance (a stale entry). The heap grows to O(E), the complexity stays O(E log V). → [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is dangerous about this code?

```csharp
var span = CollectionsMarshal.AsSpan(list);
list.Add(42);
span[0] = 100;
```

<details><summary>Answer</summary>

If `Add` caused growth, the list moved to a new array, and `span` points to the old one: the write `span[0] = 100` does not reach the list. While you hold a span from `CollectionsMarshal.AsSpan`, the list must not change. → [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does the code print?

```csharp
var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
dict.Remove("a");
dict["d"] = 4;
Console.WriteLine(string.Join(",", dict.Keys));
```

- A. `b,c,d`
- B. `d,b,c`
- C. `b,d,c`
- D. the order is random on every run

<details><summary>Answer</summary>

**B.** The removed entry goes to the free list, and `d` takes slot 0 of the entries array where `a` was. Enumeration goes over the entries array. The order is not random, but it is not guaranteed by the documentation either — do not rely on it. → [Expert](expert.en.md)

</details>

## 12. 🔴 Why does `ImmutableList<T>.Add` run in O(log n) and `ImmutableArray<T>.Add` in O(n)?

<details><summary>Answer</summary>

`ImmutableList` is an AVL tree with structural sharing: a new version recreates only the path from the root to the insertion point. `ImmutableArray` is a wrapper over an array, and a new version is a whole new array. In return `ImmutableArray` has an O(1) index and uses less memory. → [Expert](expert.en.md)

</details>

## 13. 🔴 What does the code print?

```csharp
ImmutableArray<int> items = default;
Console.WriteLine(items.IsDefault);
Console.WriteLine(items.Length);
```

<details><summary>Answer</summary>

`True`, then `NullReferenceException`. `ImmutableArray<T>` is a struct over an array, and its default value has no array. Check with `IsDefault` or `IsDefaultOrEmpty`, initialize with `[]`. → [Expert](expert.en.md)

</details>

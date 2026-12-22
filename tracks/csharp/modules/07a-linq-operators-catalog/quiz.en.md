---
title: "Quiz: LINQ operator catalog"
lang: en
track: csharp
kind: module
doc: quiz
slug: 07a-linq-operators-catalog
part: 1
tags: [linq, deferred-execution, aggregation, sorting, group-join]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: LINQ operator catalog

🌐 [Русский](quiz.ru.md) · **English**

> Legend: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `new int[0].All(x => x > 0)` return?

<details><summary>Answer</summary>

**`true`**: no element breaks the condition. → [Basics](basics.en.md#checks)

</details>

## 2. 🟢 Which operator throws if there are two matches?

- A. `First`
- B. `FirstOrDefault`
- C. `SingleOrDefault`
- D. `Any`

<details><summary>Answer</summary>

**C.** `SingleOrDefault` allows zero or one element. → [Basics](basics.en.md#one-element)

</details>

## 3. 🟢 What do `new int[0].Sum()` and `new int[0].Max()` return?

<details><summary>Answer</summary>

`0` and `InvalidOperationException`. → [Basics](basics.en.md#aggregation)

</details>

## 4. 🟢 What does the code print?

```csharp
var list = new List<int> { 1, 2 };
var query = list.Where(x => x > 0);
list.Add(3);
Console.WriteLine(query.Count());
```

<details><summary>Answer</summary>

**3**: the query runs when `Count` is called. → [Basics](basics.en.md#materialization)

</details>

## 5. 🟡 How does `Union` differ from `Concat`?

<details><summary>Answer</summary>

`Union` removes duplicates, `Concat` keeps everything. → [Advanced](advanced.en.md#sets)

</details>

## 6. 🟡 Which join operator keeps people without orders if people are on the left?

- A. `Join`
- B. `LeftJoin`
- C. `RightJoin`
- D. `Intersect`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md#joins)

</details>

## 7. 🟡 What does `ExceptBy` take as the second argument?

<details><summary>Answer</summary>

A sequence of **keys**, not elements. → [Advanced](advanced.en.md#sets)

</details>

## 8. 🟡 What does `Enumerable.Sequence(0, 10, 3)` return?

<details><summary>Answer</summary>

`0, 3, 6, 9`: the end is inclusive, but 10 is not in the progression. → [Advanced](advanced.en.md#generation)

</details>

## 9. 🟡 Is LINQ sorting stable?

<details><summary>Answer</summary>

Yes: equal keys keep their original order. → [Advanced](advanced.en.md#sorting)

</details>

## 10. 🔴 How many of 100 elements do `source.First()` and `source.GroupBy(x => x % 2).First()` read?

<details><summary>Answer</summary>

**1 and 100**: `GroupBy` buffers the source. → [Expert](expert.en.md#streaming-and-buffering)

</details>

## 11. 🔴 Which operators read the second sequence in full before the first result? (several answers)

- A. `Except`
- B. `Zip`
- C. `Join`
- D. `Concat`

<details><summary>Answer</summary>

**A and C.** → [Expert](expert.en.md#reference-all-enumerable-operators)

</details>

## 12. 🔴 Why can `OrderBy().First()` sort everything in `dotnet run app.cs`?

<details><summary>Answer</summary>

File-based apps are built with `PublishAot=true` by default, which turns on the size-optimized LINQ. → [Expert](expert.en.md#two-flavours-of-systemlinq)

</details>

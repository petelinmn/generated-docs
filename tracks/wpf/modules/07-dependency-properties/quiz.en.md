---
title: "Quiz: Dependency properties"
lang: en
track: wpf
kind: module
doc: quiz
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Dependency properties

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is a dependency property value stored?

- A) in a field declared by the developer
- B) in the property system, for values that were set
- C) in application resources

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 `Maximum = 5`, `Value = 9` assigned, then `Maximum = 10` with `CoerceValue`. What is `Value`?

<details><summary>Answer</summary>

9: the requested value was kept. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where does the reaction to a change go?

- A) in the wrapper setter
- B) in the `PropertyChangedCallback`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 What does a `ValidateValueCallback` do on `false`?

<details><summary>Answer</summary>

The assignment throws `ArgumentException`. → [Basics](basics.en.md)

</details>

## 5. 🟢 Does a view model need dependency properties?

<details><summary>Answer</summary>

No: `INotifyPropertyChanged` is enough. → [Basics](basics.en.md)

</details>

## 6. 🟡 Local `Width = 150` and an active style trigger `Width = 200`. The result?

<details><summary>Answer</summary>

150. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What brings back the style value after a local assignment?

- A) `SetCurrentValue`
- B) `ClearValue`
- C) `UpdateLayout`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does this print?

```csharp
var first = new TagList();
var second = new TagList();
first.Tags.Add("urgent");
Console.WriteLine(second.Tags.Count);
```

<details><summary>Answer</summary>

`1`: the default list is shared. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does the `Inherits` flag do?

<details><summary>Answer</summary>

The value propagates to child elements. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Order by strength: style setter, animation, local value

<details><summary>Answer</summary>

Animation, local value, style setter. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why is `AddValueChanged` dangerous?

<details><summary>Key points of a good answer</summary>

- it holds the object strongly;
- without `RemoveValueChanged` it leaks.

</details>

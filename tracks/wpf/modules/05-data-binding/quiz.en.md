---
title: "Quiz: Data binding"
lang: en
track: wpf
kind: module
doc: quiz
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Data binding

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the default source of `{Binding Customer}`?

- A) `Window`
- B) `DataContext`
- C) `Application`
- D) the element itself

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Which interface makes a property change reach the screen?

<details><summary>Answer</summary>

`INotifyPropertyChanged`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Find the bug: new orders do not appear in the list

```csharp
public List<string> Orders { get; } = [];
```

<details><summary>Answer</summary>

`List<T>` does not report changes. Use `ObservableCollection<T>`. → [Basics](basics.en.md)

</details>

## 4. 🟢 The user typed a total, the box still has focus. What is in the model?

```xml
<TextBox Text="{Binding Total}" />
```

<details><summary>Answer</summary>

The old value: `TextBox.Text` defaults to `LostFocus`. → [Basics](basics.en.md)

</details>

## 5. 🟢 What is the default mode of `TextBlock.Text`?

- A) `OneTime`
- B) `OneWay`
- C) `TwoWay`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 6. 🟡 There is no `Custmer` property. What does an element with `FallbackValue=(unknown)` show?

<details><summary>Answer</summary>

`(unknown)`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `StringFormat=d` show for 29 December 2026 on German Windows with no settings?

<details><summary>Answer</summary>

`12/29/2026`: a binding uses `en-US`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens to the binding after `CustomerText.Text = "Vera"`?

<details><summary>Answer</summary>

A one-way binding is removed. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Select all correct statements

- [ ] A) `ElementName` binds to an element by name
- [ ] B) `TargetNullValue` applies to a missing property
- [ ] C) `MultiBinding` combines several sources

<details><summary>Answer</summary>

**A, C.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Can `ConverterParameter` be bound?

<details><summary>Answer</summary>

No: it is not a dependency property. Use `MultiBinding`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why is a window element not found by `ElementName` from a context menu?

<details><summary>Key points of a good answer</summary>

- a menu lives in a separate tree;
- the name is looked up in another name scope;
- the workaround is a binding through `PlacementTarget`.

</details>

---
title: "Quiz: Events and input"
lang: en
track: wpf
kind: module
doc: quiz
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Events and input

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which comes first?

- A) `MouseDown`
- B) `PreviewMouseDown`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Which way does a bubbling event go?

<details><summary>Answer</summary>

From the source to the root. → [Basics](basics.en.md)

</details>

## 3. 🟢 In a `Button.Click` handler on a panel, what is `sender`?

- A) `Button`
- B) `StackPanel`
- C) `Window`

<details><summary>Answer</summary>

**B.** The button is in `e.Source`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `e.Handled = true` do?

<details><summary>Answer</summary>

Further ordinary handlers are not called. → [Basics](basics.en.md)

</details>

## 5. 🟢 Find the bug: the handler is never called

```csharp
PayButton.MouseLeftButtonDown += OnPay;
```

<details><summary>Answer</summary>

The button swallows the event. Use `Click`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Order: class handler, instance handler, parent handler

<details><summary>Answer</summary>

Class, instance, parent. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Does a paste go through `PreviewTextInput`?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does typing "4", "x", "2" give in a digits-only box?

<details><summary>Answer</summary>

`42`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which event is direct?

- A) `MouseEnter`
- B) `Click`
- C) `KeyDown`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 10. 🔴 A panel gets no clicks on empty space. Why?

<details><summary>Answer</summary>

No background; `Transparent` fixes it. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you detect Alt+S in `KeyDown`?

<details><summary>Answer</summary>

`e.Key == Key.System && e.SystemKey == Key.S`. → [Expert](expert.en.md)

</details>

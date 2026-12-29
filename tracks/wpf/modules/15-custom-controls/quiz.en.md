---
title: "Quiz: Custom controls"
lang: en
track: wpf
kind: module
doc: quiz
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Custom controls

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do you choose for a repeating block of existing controls in your application?

<details><summary>Answer</summary>

`UserControl`. → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you declare a property that accepts a binding?

<details><summary>Answer</summary>

`DependencyProperty.Register`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is wrong with `DataContext = this` in a `UserControl`?

<details><summary>Answer</summary>

Outer bindings look for properties on the control. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which of the two lets you replace the look?

<details><summary>Answer</summary>

Custom control. → [Basics](basics.en.md)

</details>

## 5. 🟢 Where is the default style of a custom control?

<details><summary>Answer</summary>

`Themes/Generic.xaml`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why unsubscribe in `OnApplyTemplate`?

<details><summary>Answer</summary>

The template may change. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A template lacks `PART_Increase`. What should the control do?

<details><summary>Answer</summary>

Work without it. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What sets `Value` from inside?

<details><summary>Answer</summary>

`SetCurrentValue`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `ThemeInfo` say?

<details><summary>Answer</summary>

Where theme dictionaries are. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Markup value 2, `SetCurrentValue(5)`, maximum 3 and back to 100. What is `Value`?

<details><summary>Answer</summary>

2 — the base value came back. → [Expert](expert.en.md)

</details>

## 11. 🔴 What does a custom numeric control need for accessibility?

<details><summary>Key points of a good answer</summary>

- `OnCreateAutomationPeer`;
- a value pattern;
- an element name.

</details>

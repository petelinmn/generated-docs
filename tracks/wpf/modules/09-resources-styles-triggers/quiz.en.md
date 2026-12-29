---
title: "Quiz: Resources, styles, triggers"
lang: en
track: wpf
kind: module
doc: quiz
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Resources, styles, triggers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you declare a style for all buttons in scope?

- A) with `TargetType` and no `x:Key`
- B) with `x:Key="Button"`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `BasedOn` do?

<details><summary>Answer</summary>

Inherits another style. → [Basics](basics.en.md)

</details>

## 3. 🟢 `Foreground="Gray"` on an element and a style trigger on `Foreground`. What happens?

<details><summary>Answer</summary>

It stays gray. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which trigger looks at model data?

- A) `Trigger`
- B) `DataTrigger`
- C) `EventTrigger`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟢 Does a `CheckBox` get the implicit `Button` style?

<details><summary>Answer</summary>

No: the type must match exactly. → [Basics](basics.en.md)

</details>

## 6. 🟡 The theme was changed by replacing a dictionary. What does not change?

- A) `DynamicResource`
- B) `StaticResource`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Two merged dictionaries with one key. Which wins?

<details><summary>Answer</summary>

The second. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 An implicit `TextBlock` style in window resources. Does the button text turn red?

<details><summary>Answer</summary>

No: the template boundary. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `Application.Current.ThemeMode` in code require?

<details><summary>Answer</summary>

Suppressing `WPF0001`: the API is experimental. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Where does WPF look after `Application.Resources`?

<details><summary>Answer</summary>

In the theme, then in system resources. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you make a "total greater than 1000" trigger?

<details><summary>Key points of a good answer</summary>

- a `bool` model property and a `DataTrigger`;
- or a converter in the trigger binding.

</details>

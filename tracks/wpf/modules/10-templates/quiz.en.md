---
title: "Quiz: Templates"
lang: en
track: wpf
kind: module
doc: quiz
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Templates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What changes the structure of a button?

- A) `Style` with setters
- B) `ControlTemplate`
- C) `DataTemplate`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Where does `Content` go in a template?

<details><summary>Answer</summary>

Into `ContentPresenter`. → [Basics](basics.en.md)

</details>

## 3. 🟢 `Background` is set on a button whose template lacks `TemplateBinding`. What happens?

<details><summary>Answer</summary>

Nothing changes. → [Basics](basics.en.md)

</details>

## 4. 🟢 How does a list know how to show an `Order` without `ItemTemplate`?

<details><summary>Answer</summary>

An implicit `DataTemplate` with `DataType`. → [Basics](basics.en.md)

</details>

## 5. 🟢 What is shown for an object without a template?

<details><summary>Answer</summary>

`ToString()`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Text in a `TextBox` with a custom template is invisible. What is missing?

<details><summary>Answer</summary>

`PART_ContentHost`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `DataTemplateSelector` for?

<details><summary>Answer</summary>

Choosing a template by value at creation. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which visual state does a disabled button get?

<details><summary>Answer</summary>

`Disabled` of `CommonStates`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 A value changes at run time and the look must follow. What do you choose?

- A) `DataTemplateSelector`
- B) `DataTrigger`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does `Template.FindName` return in the window constructor?

<details><summary>Answer</summary>

Usually `null`: the template is not applied yet. → [Expert](expert.en.md)

</details>

## 11. 🔴 A two-way link from inside a template is needed. How?

<details><summary>Key points of a good answer</summary>

- a `Binding` with `RelativeSource TemplatedParent`;
- `Mode=TwoWay`.

</details>

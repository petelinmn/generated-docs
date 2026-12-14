---
title: "Quiz: MudBlazor"
lang: en
track: blazor
kind: library
doc: quiz
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# Quiz: MudBlazor

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What does `AddMudServices` register?

<details><summary>Answer</summary>

The library's services, including dialogs and notifications. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where are providers placed?

<details><summary>Answer</summary>

In the layout, one of each. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `Immediate="true"` do?

<details><summary>Answer</summary>

The value is updated on every keystroke. → [Basics](basics.en.md)

</details>

## 4. 🟢 What must be linked in `App.razor`? A. Only the package B. The library's CSS and script C. jQuery

<details><summary>Answer</summary>

B. → [Basics](basics.en.md)

</details>

## 5. 🟡 Model attributes are not validated in `MudForm`. What is forgotten?

<details><summary>Answer</summary>

`For` on the field. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you get a dialog's answer?

<details><summary>Answer</summary>

`await dialog.Result`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. `EditForm` works with MudBlazor components. B. A dialog needs a provider. C. `MudDataGrid` cannot use server data.

<details><summary>Answer</summary>

A and B. There is `ServerData`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 You changed `Primary` but the top bar did not change. Why?

<details><summary>Answer</summary>

It has its own `AppbarBackground`. → [Expert](expert.en.md)

</details>

## 9. 🔴 What does the error about a second section subscriber mean?

<details><summary>Answer</summary>

Two `MudPopoverProvider`s. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does a test need besides the services?

<details><summary>Answer</summary>

Loose JSInterop and the popover provider. → [Expert](expert.en.md)

</details>

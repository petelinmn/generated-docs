---
title: "Quiz: Validation"
lang: en
track: winforms
kind: module
doc: quiz
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Validation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which event validates a field?

<details><summary>Answer</summary>

`Validating`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Who shows the error icon?

<details><summary>Answer</summary>

`ErrorProvider`. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you clear an error?

<details><summary>Answer</summary>

`SetError(control, "")`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `ValidateChildren` return if one field is bad?

<details><summary>Answer</summary>

`false`. → [Basics](basics.en.md)

</details>

## 5. 🟢 Does `Validated` follow a cancellation?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 6. 🟡 What `CausesValidation` should a cancel button have?

<details><summary>Answer</summary>

`false`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does an invalid field block in the default mode?

<details><summary>Answer</summary>

Leaving focus and closing the form. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where does `ErrorProvider` get model errors from?

<details><summary>Answer</summary>

`IDataErrorInfo` / `INotifyDataErrorInfo`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a `ToolStrip` button not trigger validation?

<details><summary>Answer</summary>

It does not take focus. → [Expert](expert.en.md)

</details>

## 10. 🔴 The order of events on leaving a field?

<details><summary>Answer</summary>

`Leave`, `Validating`, `Validated`. → [Expert](expert.en.md)

</details>

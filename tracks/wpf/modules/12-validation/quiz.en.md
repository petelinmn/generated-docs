---
title: "Quiz: Validation"
lang: en
track: wpf
kind: module
doc: quiz
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Validation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A rule returned an error. What is in the model?

- A) the new value
- B) the old value

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Which interface reports view model errors?

<details><summary>Answer</summary>

`INotifyDataErrorInfo`. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you know whether an element has an error?

<details><summary>Answer</summary>

`Validation.GetHasError`. → [Basics](basics.en.md)

</details>

## 4. 🟢 `INotifyDataErrorInfo` and an empty name: is it written to the model?

<details><summary>Answer</summary>

Yes. → [Basics](basics.en.md)

</details>

## 5. 🟢 `abc` is typed into an `int` field. Is the setter called?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 6. 🟡 What turns setter exceptions into errors?

<details><summary>Answer</summary>

`ValidatesOnExceptions=True`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `AdornedElementPlaceholder` mark?

<details><summary>Answer</summary>

The place of the validated control inside the error template. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 A group's `CommitEdit` returned `false`. What was written?

<details><summary>Answer</summary>

Nothing. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 An async check returns after new input. What do you do?

<details><summary>Answer</summary>

Discard the stale answer. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does a `RawProposedValue` rule receive?

<details><summary>Answer</summary>

The control's value before the converter. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you block "Save" accounting for conversion errors?

<details><summary>Key points of a good answer</summary>

- view errors (`Validation.HasError`, the `Validation.Error` event with `NotifyOnValidationError`);
- together with the view model's `HasErrors`.

</details>

---
title: "Quiz: Data binding"
lang: en
track: winforms
kind: module
doc: quiz
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Data binding

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `DataBindings.Add("Text", order, "Customer")` do?

<details><summary>Answer</summary>

Ties the control's `Text` to the `Customer` property. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which list reports additions?

- A) `List<T>`
- B) `BindingList<T>`
- C) `Array`

<details><summary>Answer</summary>

**B.** The others do not notify. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which interface reports a property change?

<details><summary>Answer</summary>

`INotifyPropertyChanged`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `BindingSource` keep besides data?

<details><summary>Answer</summary>

The current position. → [Basics](basics.en.md)

</details>

## 5. 🟢 The default update mode?

<details><summary>Answer</summary>

`OnValidation`. → [Basics](basics.en.md)

</details>

## 6. 🟡 An object without notifications is changed from code. What is in the field?

<details><summary>Answer</summary>

The old value. → [Basics](basics.en.md)

</details>

## 7. 🟡 Which event turns a number into a currency string?

<details><summary>Answer</summary>

`Format`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you get the current customer's lines in a second list?

<details><summary>Answer</summary>

`new BindingSource(customers, "Lines")`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What happens on closing the form after unparsable input?

<details><summary>Answer</summary>

The form does not close until the value is fixed or restored. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Does `BindingSource.Filter` filter a `BindingList<T>`?

<details><summary>Answer</summary>

No: `SupportsFiltering` is `False`. → [Expert](expert.en.md)

</details>

## 11. 🔴 What is needed to undo a row edit?

<details><summary>Answer</summary>

`IEditableObject`. → [Expert](expert.en.md)

</details>

---
title: "Quiz: 06 · Forms"
lang: en
track: vue
kind: module
doc: quiz
slug: 06-forms
part: 2
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Forms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Three checkboxes are linked to one array. What is in it?

- A) `true` and `false` in order
- B) the `value` of the checked ones
- C) the numbers of the checked ones
- D) the last checked one

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How is it better to keep errors?

- A) a separate `ref` updated in every handler
- B) a `computed` of the form data
- C) in the DOM
- D) in `localStorage`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is the handler put on `submit` and not on the button?

- A) it is shorter
- B) a form is sent with the Enter key too
- C) a button has no event
- D) otherwise `v-model` does not work

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What is the flag `touched` for?

- A) not to show an error before the input
- B) to speed the form up
- C) to save the data
- D) for the server

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 5. 🟢 The age is checked in the browser. Is a check on the server needed?

<details>
<summary>Answer</summary>


Yes: a request can be sent without the page. → [Basics](basics.en.md)


</details>

## 6. 🟡 A login is taken, and only the server knows it. How to show this?

- A) reload the page
- B) return 422 with an error of the field and show it at the field
- C) print to the console
- D) keep a list of logins in the browser

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `schema.safeParse(form)` return?

- A) an exception on an error
- B) an object with `success` and `data` or `error`
- C) `true` or `false`
- D) a string

<details>
<summary>Answer</summary>


**B.** An exception is thrown by `parse`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does "Cancel" in a profile form not return the former name?

- A) there is no `.lazy`
- B) the form changed the original object and not a copy
- C) a `key` is needed
- D) a `watch` is needed

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Which field to choose for a card number?

<details>
<summary>Answer</summary>


A text one with `inputmode="numeric"` and `autocomplete="cc-number"`: it is not a number, and leading zeros matter. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A field with `v-model.number` was cleared. What is in the data?

- A) `0`
- B) `null`
- C) `NaN`
- D) `''`

<details>
<summary>Answer</summary>


**D.** → [Expert](expert.en.md)


</details>

## 11. 🔴 How does a screen reader learn about an error of a field?

<details>
<summary>Answer</summary>


`aria-invalid="true"` and `aria-describedby` with the `id` of the error text. → [Expert](expert.en.md)


</details>

## 12. 🔴 What is `v-model="x"` on your own component compiled to?

<details>
<summary>Answer</summary>


`modelValue` with the value and a handler `onUpdate:modelValue` that writes the new one. → [Expert](expert.en.md)


</details>

---
title: "Quiz: Forms"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Forms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which field is not submitted?

- A) an empty one with `name`
- B) one without `name`
- C) `readonly`
- D) `hidden`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a checked checkbox without `value` send?

<details><summary>Answer</summary>

`on`.

</details>

## 3. 🟢 Where is the data with `method="get"`?

<details><summary>Answer</summary>

In the query string of the address.

</details>

## 4. 🟢 Find the mistake: `<form method="post"><input type="file" name="f"></form>`

<details><summary>Answer</summary>

No `enctype="multipart/form-data"`: only the file name is sent.

</details>

## 5. 🟡 Does an empty field with `pattern="\d{5}"` and no `required` pass validation?

<details><summary>Answer</summary>

Yes.

</details>

## 6. 🟡 Does `submit` fire if a required field is empty?

<details><summary>Answer</summary>

No, `invalid` fires.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select the correct statements

- [ ] A) `form.submit()` validates fields.
- [ ] B) `requestSubmit()` fires the event.
- [ ] C) The `value` of a number field is a string.
- [ ] D) A `disabled` field is sent.

<details><summary>Answer</summary>

**B, C.**

</details>

## 8. 🟡 How to add the pressed button to `FormData`?

<details><summary>Answer</summary>

`new FormData(form, event.submitter)`.

</details>

## 9. 🔴 Which button acts on Enter in a field?

<details><summary>Answer</summary>

The first submit button in document order.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is browser validation not enough?

<details><summary>Key points of a good answer</summary>

- a request can be sent without the page;
- attributes and script can be changed by the user;
- the server must check the rules.

</details>

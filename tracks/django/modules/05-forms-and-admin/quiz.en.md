---
title: "Quiz: 05 · Forms and the admin"
lang: en
track: django
kind: module
doc: quiz
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 05 · Forms and the admin

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to take checked data from?

- A) `request.POST`
- B) `form.data`
- C) `form.cleaned_data`
- D) `form.initial`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What distinguishes a `ModelForm`?

<details>
<summary>Answer</summary>


Fields and some checks come from the model, and it has `save()`. → [Basics](basics.en.md)


</details>

## 3. 🟢 A `POST` without a CSRF token:

- A) 200
- B) 403
- C) 404
- D) 302

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What to do after a successful save?

<details>
<summary>Answer</summary>


Redirect. → [Basics](basics.en.md)


</details>

## 5. 🟡 Where to check a rule linking two fields?

<details>
<summary>Answer</summary>


In `clean`. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What must `clean_<field>` return?

<details>
<summary>Answer</summary>


The field value: it replaces the previous one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Does an action with `update()` call `save()`?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Without `validate_max` the `max_num` value:

<details>
<summary>Answer</summary>


Limits how many forms are shown but is not a validation rule by number (apart from a hard protective limit). → [Expert](expert.en.md)


</details>

## 9. 🔴 `initial` and an empty submitted field:

<details>
<summary>Answer</summary>


`initial` is not substituted. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does a model's `save()` call `full_clean`?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

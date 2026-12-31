---
title: "Quiz: 07 · Django REST framework"
lang: en
track: django
kind: module
doc: quiz
slug: 07-rest-framework
part: 2
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Django REST framework

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What determines which fields a client sees?

- A) `list_display`
- B) the serializer's `fields`
- C) the order of model fields
- D) the router

<details>
<summary>Answer</summary>


**B.** `list_display` belongs to the admin. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does a `POST` with a wrong price return?

<details>
<summary>Answer</summary>


`400` and a dictionary of errors by fields. → [Basics](basics.en.md)


</details>

## 3. 🟢 How does `PATCH` differ from `PUT`?

<details>
<summary>Answer</summary>


`PATCH` changes what is passed, `PUT` demands all required fields. → [Basics](basics.en.md)


</details>

## 4. 🟢 Where to record the author of an object?

<details>
<summary>Answer</summary>


In `perform_create`, from `request.user`. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `IsAuthenticatedOrReadOnly` do?

<details>
<summary>Answer</summary>


Everyone may read, those logged in may change. → [Basics](basics.en.md)


</details>

## 6. 🟡 Does `has_object_permission` check the objects of a list?

<details>
<summary>Answer</summary>


No, a list is filtered in `get_queryset`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where do extra queries come from with nested reviews?

<details>
<summary>Answer</summary>


Reviews are loaded separately for every object; `prefetch_related` is needed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When is `CursorPagination` needed?

<details>
<summary>Answer</summary>


For large tables and feeds where a page number is expensive. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Two simultaneous `POST`s with one name. What happens?

<details>
<summary>Answer</summary>


Both pass the check, the second gets an `IntegrityError` from the database. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does DRF call the model's `clean()` method?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

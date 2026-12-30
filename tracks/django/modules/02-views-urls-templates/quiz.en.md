---
title: "Quiz: 02 · Views, URLs, templates"
lang: en
track: django
kind: module
doc: quiz
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · Views, URLs, templates

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Route `catalog/<int:pk>/`, request `/catalog/abc/`:

- A) 400
- B) 404
- C) 500
- D) the view receives `"abc"`

<details>
<summary>Answer</summary>


**B.** The converter did not match, so the route does not apply. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `{% extends "base.html" %}` do?

- A) inserts the file at this place
- B) takes the parent skeleton and replaces its blocks
- C) loads filters
- D) copies CSS

<details>
<summary>Answer</summary>


**B.** Inserting a fragment is `include`. → [Basics](basics.en.md)


</details>

## 3. 🟢 `{{ text }}` where `text = "<b>x</b>"` gives:

- A) a bold x
- B) the escaped text `<b>x</b>` on the page
- C) an error
- D) an empty string

<details>
<summary>Answer</summary>


**B.** Auto-escaping is on by default. → [Basics](basics.en.md)


</details>

## 4. 🟢 A missing variable in a template:

- A) `KeyError`
- B) an empty string
- C) the text `None`
- D) 500

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 A `View` class with a `get` method receives `DELETE`:

- A) 404
- B) 405 with an `Allow` header
- C) `get` is called
- D) 500

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Why redirect after a successful `POST`?

- A) it is faster
- B) so that a page reload does not repeat the request
- C) CSRF requires it
- D) otherwise HTML cannot be returned

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where must a module with custom filters live?

- A) `app/filters.py`
- B) `app/templatetags/name.py`
- C) `templates/tags.py`
- D) `settings.py`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 What does `resolve("/tea/new/").func.__name__` give if `tea/<slug:slug>/` is above `tea/new/`?

<details>
<summary>Answer</summary>


`by_slug` (the general view): the first match wins. → [Expert](expert.en.md)


</details>

## 9. 🔴 What is true about `as_view()`? (several answers)

- A) it creates a new instance for every request
- B) class attributes are shared between requests
- C) there is one instance per application
- D) `as_view` arguments become instance attributes

<details>
<summary>Answer</summary>


**A, B, D.** → [Expert](expert.en.md)


</details>

## 10. 🔴 A template `{{ cart.clear }}` where `clear` is an unmarked method without arguments:

- A) nothing is called
- B) the method runs
- C) a template error
- D) `<bound method>` is printed

<details>
<summary>Answer</summary>


**B.** The protection is the `alters_data = True` attribute. → [Expert](expert.en.md)


</details>

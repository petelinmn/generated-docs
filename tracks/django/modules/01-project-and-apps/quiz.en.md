---
title: "Quiz: 01 · Project and apps"
lang: en
track: django
kind: module
doc: quiz
slug: 01-project-and-apps
part: 1
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · Project and apps

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a Django app?

- A) the whole site
- B) a Python package with one area of responsibility
- C) a web server process
- D) the settings file

<details>
<summary>Answer</summary>


**B.** The whole site is a project. → [Basics](basics.en.md)


</details>

## 2. 🟢 Where is the root URLconf set?

- A) `manage.py`
- B) `ROOT_URLCONF` in settings
- C) `apps.py`
- D) `INSTALLED_APPS`

<details>
<summary>Answer</summary>


**B.** The setting names the module with the `urlpatterns` list. → [Basics](basics.en.md)


</details>

## 3. 🟢 The root route is `path("shop/", include("catalog.urls"))`, the app has `path("new/", ...)`. Which address matches?

- A) `/new/`
- B) `/catalog/new/`
- C) `/shop/new/`
- D) `/shop/catalog/new/`

<details>
<summary>Answer</summary>


**C.** The prefix from `include` is cut off and the rest is compared with the app routes. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is required in a standalone script that uses Django?

- A) `runserver`
- B) `django.setup()` after pointing to the settings
- C) `migrate`
- D) `collectstatic`

<details>
<summary>Answer</summary>


**B.** Without it the app registry is empty. → [Basics](basics.en.md)


</details>

## 5. 🟡 `os.environ["DEBUG"] = "False"`, and settings say `DEBUG = bool(os.environ["DEBUG"])`. What is the result?

- A) `False`
- B) `True`
- C) `None`
- D) an error

<details>
<summary>Answer</summary>


**B.** A non-empty string is truthy. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What is true about `ready()`? (several answers)

- A) it is called after all models are loaded
- B) it is called on every request
- C) it is suitable for connecting signals
- D) it is suitable for filling tables with data

<details>
<summary>Answer</summary>


**A, C.** It runs at startup, including during `migrate`, so database queries in it are dangerous. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to build the address of the `detail` route of an app with the `catalog` namespace?

- A) `reverse("detail.catalog")`
- B) `reverse("catalog:detail", args=[7])`
- C) `resolve("catalog:detail")`
- D) `"/catalog/" + "detail"`

<details>
<summary>Answer</summary>


**B.** `resolve` works the other way — from a path. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Where must the file of a custom command `pricelist` be?

- A) `shop/commands/pricelist.py`
- B) `shop/management/commands/pricelist.py`
- C) `manage/pricelist.py`
- D) `shop/pricelist.py`

<details>
<summary>Answer</summary>


**B.** The app must also be in `INSTALLED_APPS`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What does the code print?

```python
from django.conf import settings
from django.test.utils import override_settings

settings.configure(LIMIT=10)
LIMIT = settings.LIMIT
with override_settings(LIMIT=1):
    print(LIMIT, settings.LIMIT)
```

<details>
<summary>Answer</summary>


`10 1`. The module variable got its value at import time. → [Expert](expert.en.md)


</details>

## 10. 🔴 In what order does Django load a project?

- A) models → settings → `ready()`
- B) settings → `AppConfig` → models → `ready()`
- C) `ready()` → settings → models
- D) settings → `ready()` → models

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

---
title: "Квиз: 07 · Django REST framework"
lang: ru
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

# Квиз: 07 · Django REST framework

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что определяет, какие поля увидит клиент?

- A) `list_display`
- B) `fields` сериализатора
- C) порядок полей модели
- D) маршрутизатор

<details>
<summary>Ответ</summary>


**B.** `list_display` относится к админке. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `POST` с неверной ценой?

<details>
<summary>Ответ</summary>


`400` и словарь ошибок по полям. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Чем `PATCH` отличается от `PUT`?

<details>
<summary>Ответ</summary>


`PATCH` меняет переданное, `PUT` требует все обязательные поля. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где записать автора объекта?

<details>
<summary>Ответ</summary>


В `perform_create`, из `request.user`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делает `IsAuthenticatedOrReadOnly`?

<details>
<summary>Ответ</summary>


Читать могут все, изменять — вошедшие. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Проверит ли `has_object_permission` объекты списка?

<details>
<summary>Ответ</summary>


Нет, список фильтруют в `get_queryset`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Откуда лишние запросы при вложенных отзывах?

<details>
<summary>Ответ</summary>


Отзывы загружаются отдельно для каждого объекта; нужен `prefetch_related`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Когда нужен `CursorPagination`?

<details>
<summary>Ответ</summary>


Для больших таблиц и лент, где номер страницы дорог. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Два одновременных `POST` с одним именем. Что случится?

<details>
<summary>Ответ</summary>


Оба пройдут проверку, второй получит `IntegrityError` от базы. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Вызовет ли DRF метод `clean()` модели?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

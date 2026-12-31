---
title: "Квиз: 06 · Стратегии загрузки"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 06 · Стратегии загрузки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда выполняется ленивая загрузка?

<details>
<summary>Ответ</summary>


При первом обращении к атрибуту. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 10 заказов, ленивый доступ только к `lines`. Запросов:

- A) 1
- B) 2
- C) 11
- D) 20

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Чем удобен `selectinload` для коллекций?

<details>
<summary>Ответ</summary>


Один дополнительный запрос и нет повторов строк. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Когда нужен `unique()`?

<details>
<summary>Ответ</summary>


При `joinedload` коллекции. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем `raiseload`?

<details>
<summary>Ответ</summary>


Превратить незапланированный запрос в ошибку. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Уже есть `join` для фильтра. Как заполнить связь?

<details>
<summary>Ответ</summary>


`contains_eager`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `limit(2)` с `joinedload` коллекции вернёт:

<details>
<summary>Ответ</summary>


Два заказа: запрос оборачивается в подзапрос. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что делает `load_only`?

<details>
<summary>Ответ</summary>


Читает только указанные столбцы. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Можно ли фильтровать по таблице из `joinedload`?

<details>
<summary>Ответ</summary>


Нет: нужен явный `join`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Зачем `populate_existing`?

<details>
<summary>Ответ</summary>


Обновить уже загруженные объекты и связи результатом запроса. → [Экспертная теория](expert.ru.md)


</details>

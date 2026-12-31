---
title: "Квиз: 07 · Сложные запросы"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Сложные запросы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужно показать каждый заказ и накопленную сумму. Что выбрать?

- A) `group_by`
- B) `func.sum(...).over(order_by=...)`
- C) `scalar_subquery()`
- D) `union_all`

<details>
<summary>Ответ</summary>


**B.** Окно сохраняет строки; A сжал бы их. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как обратиться к столбцу подзапроса?

<details>
<summary>Ответ</summary>


Через `.c`: `spent.c.spent`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда CTE удобнее подзапроса?

<details>
<summary>Ответ</summary>


Когда результат нужен несколько раз или шагов много. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что такое `excluded` в upsert?

<details>
<summary>Ответ</summary>


Строка, которую пытались вставить. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `insert` для upsert берут из диалекта?

<details>
<summary>Ответ</summary>


Синтаксис конфликта у СУБД разный. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает `aliased(Order, numbered)`?

<details>
<summary>Ответ</summary>


Отображает столбцы подзапроса на модель: запрос вернёт объекты. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем в рекурсии условие на глубину?

<details>
<summary>Ответ</summary>


Цикл в данных сделал бы запрос бесконечным. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему `number == 1` проверяется во внешнем запросе?

<details>
<summary>Ответ</summary>


Окна вычисляются после `WHERE`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 `NOT IN (подзапрос)` вернул пустоту, хотя строки есть. Причина?

<details>
<summary>Ответ</summary>


В подзапросе есть `NULL`; берите `NOT EXISTS`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `last_value` возвращает текущую строку. Как исправить?

<details>
<summary>Ответ</summary>


Расширить окно: `rows=(None, None)`. → [Экспертная теория](expert.ru.md)


</details>

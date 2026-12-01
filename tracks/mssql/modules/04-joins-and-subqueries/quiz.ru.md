---
title: "Квиз: соединения и подзапросы"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: соединения и подзапросы

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md). Данные — из базовой теории.

## 1. 🟢 Сколько строк вернёт `customers LEFT JOIN orders` по клиенту?

- A) 3
- B) 4
- C) 5
- D) 12

<details><summary>Ответ</summary>

**B.** Три пары и строка Eve без заказа. 3 — это `INNER`, 5 — `FULL`, 12 — `CROSS`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `CROSS JOIN`?

<details><summary>Ответ</summary>

Все комбинации строк. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему у Eve `COUNT(*)` равен 1?

<details><summary>Ответ</summary>

Внешнее соединение даёт для неё одну строку с `NULL`; `COUNT(o.id)` вернёт 0. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Найдите ошибку: `SELECT id FROM customers c JOIN orders o ON o.customer_id = c.id;`

<details><summary>Ответ</summary>

`id` есть в обеих таблицах: имя неоднозначно. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Где фильтр, чтобы не потерять клиентов без крупных заказов?

<details><summary>Ответ</summary>

В `ON`: `WHERE` отбросил бы строки с `NULL`. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что вернёт `NOT IN`, если в подзапросе есть `NULL`?

<details><summary>Ответ</summary>

Ничего. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Отличие `OUTER APPLY` от `CROSS APPLY`?

<details><summary>Ответ</summary>

Первый сохраняет левые строки без результата. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Отметьте верное о CTE

- [ ] A) Виден в пределах одной инструкции
- [ ] B) Всегда сохраняется во временную таблицу
- [ ] C) Может быть рекурсивным
- [ ] D) Живёт до конца сессии

<details><summary>Ответ</summary>

**A, C.** Результат не материализуется и не переживает инструкцию. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Рекурсия на 200 уровней без подсказок?

<details><summary>Ответ</summary>

Ошибка 530: предел 100. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Какой алгоритм строит таблицу в памяти?

<details><summary>Ответ</summary>

Hash Join. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что вернёт `x > ALL` по пустому набору?

<details><summary>Ответ</summary>

Истину для любой строки. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: отчёт по клиентам с суммами заказов и платежей завышает оба числа. Почему и как исправить?

<details><summary>Ключевые пункты ответа</summary>

Две связи «многие» перемножают строки; агрегировать каждую отдельно и соединять результаты.

→ [Экспертная теория](expert.ru.md)

</details>

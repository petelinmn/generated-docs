---
title: "Квиз: соединения (JOIN)"
lang: ru
track: sql
kind: module
doc: quiz
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
status: draft
updated: 2026-12-15
---

# Квиз: соединения (JOIN)

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какое соединение сохраняет все строки левой таблицы?

- A) INNER
- B) CROSS
- C) LEFT
- D) нет такого

<details><summary>Ответ</summary>

**C.** С `NULL` у несовпавших.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько строк у `CROSS JOIN` 2 и 2 строк?

- A) 4
- B) 2
- C) 1
- D) 0

<details><summary>Ответ</summary>

**A.** n × m.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как получить клиентов без заказов?

- A) INNER JOIN
- B) CROSS JOIN
- C) UNION
- D) LEFT JOIN ... IS NULL или NOT EXISTS

<details><summary>Ответ</summary>

**D.** Anti-join.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое self join?

- A) два сервера
- B) соединение таблицы с самой собой
- C) без условия
- D) только `RIGHT`

<details><summary>Ответ</summary>

**B.** Иерархии, пары.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что вернёт INNER JOIN для строк без совпадения?

- A) строки с `NULL`
- B) ошибку
- C) ничего (отбросит)
- D) ноль

<details><summary>Ответ</summary>

**C.** Только совпавшие пары.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Куда ставить фильтр по правой таблице в LEFT JOIN, чтобы сохранить левые строки?

- A) в `WHERE`
- B) в `ON`
- C) в `ORDER BY`
- D) в `LIMIT`

<details><summary>Ответ</summary>

**B.** Иначе `LEFT` вырождается.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как правильно считать заказы после LEFT JOIN?

- A) `count(*)`
- B) `sum(1)`
- C) `max(*)`
- D) `count(o.id)`

<details><summary>Ответ</summary>

**D.** `NULL` не считается.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему два JOIN «ко многим» опасны?

- A) строки перемножаются, суммы раздуваются
- B) медленнее индекса
- C) нельзя
- D) меняют схему

<details><summary>Ответ</summary>

**A.** 2 × 2 = 4.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какой алгоритм строит хеш-таблицу по меньшей таблице?

- A) Merge Join
- B) Nested Loop
- C) Hash Join
- D) Seq Scan

<details><summary>Ответ</summary>

**C.** Виден в `EXPLAIN`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что делает `EXISTS`?

- A) строит произведение
- B) проверяет наличие связанных строк
- C) сортирует
- D) удаляет

<details><summary>Ответ</summary>

**B.** Не размножает строки.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Как сопоставить `NULL` с `NULL` в условии соединения?

- A) `=`
- B) `==`
- C) `LIKE`
- D) `IS NOT DISTINCT FROM`

<details><summary>Ответ</summary>

**D.** `=` даёт неизвестность.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делает `LATERAL`?

- A) позволяет правой части ссылаться на столбцы левой
- B) шифрует
- C) блокирует
- D) объединяет типы

<details><summary>Ответ</summary>

**A.** Подзапрос на каждую строку.
→ [Экспертная](expert.ru.md)

</details>

---
title: "Квиз: sELECT"
lang: ru
track: sql
kind: module
doc: quiz
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
status: draft
updated: 2026-12-15
---

# Квиз: sELECT

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что даёт `AS` в списке выбора?

- A) фильтр
- B) псевдоним столбца
- C) сортировку
- D) индекс

<details><summary>Ответ</summary>

**B.** Имя результата.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой оператор ищет по шаблону без учёта регистра в PostgreSQL?

- A) `=`
- B) `LIKE`
- C) `IN`
- D) `ILIKE`

<details><summary>Ответ</summary>

**D.** Расширение PostgreSQL.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `7 / 2` для целых?

- A) 3
- B) 3.5
- C) 4
- D) ошибка

<details><summary>Ответ</summary>

**A.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `DISTINCT`?

- A) сортирует
- B) считает
- C) убирает дубликаты строк
- D) шифрует

<details><summary>Ответ</summary>

**C.** По всем столбцам списка.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Гарантирует ли `LIMIT 3` одни и те же строки без `ORDER BY`?

- A) да
- B) нет
- C) только для ключа
- D) только в PostgreSQL

<details><summary>Ответ</summary>

**B.** Порядок не определён.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Почему `WHERE p > 100` падает, если `p` — псевдоним?

- A) опечатка
- B) нет индекса
- C) `WHERE` выполняется до `SELECT`
- D) типы не совпали

<details><summary>Ответ</summary>

**C.** Проверено: column "p" does not exist.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что даёт keyset-пагинация?

- A) постоянную стоимость страницы
- B) переход на любую страницу
- C) сортировку
- D) дубликаты

<details><summary>Ответ</summary>

**A.** Через условие по ключу.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Где окажется `NULL` при `ORDER BY x DESC` по умолчанию?

- A) в конце
- B) пропадёт
- C) случайно
- D) в начале

<details><summary>Ответ</summary>

**D.** `NULL` больше всех.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как привести число к тексту?

- A) `price::text`
- B) `price.text`
- C) `text(price)` всегда
- D) нельзя

<details><summary>Ответ</summary>

**B.** Или `CAST(price AS text)`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что делает `CASE`?

- A) цикл
- B) соединение
- C) условное выражение
- D) индекс

<details><summary>Ответ</summary>

**C.** Первая истинная ветка.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Чем `round(2.5)` для `float8` отличается от `numeric`?

- A) ничем
- B) даёт 3
- C) падает
- D) даёт 2 (к чётному), а `numeric` — 3

<details><summary>Ответ</summary>

**D.** Проверено.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делает `WITH TIES`?

- A) включает строки, равные последней по ключу сортировки
- B) удаляет дубликаты
- C) связывает таблицы
- D) блокирует строки

<details><summary>Ответ</summary>

**A.** Часть `FETCH FIRST`.
→ [Экспертная](expert.ru.md)

</details>

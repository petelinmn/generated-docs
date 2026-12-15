---
title: "Квиз: подзапросы и CTE"
lang: ru
track: sql
kind: module
doc: quiz
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
status: draft
updated: 2026-12-15
---

# Квиз: подзапросы и CTE

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернёт скалярный подзапрос без строк?

- A) ошибку
- B) 0
- C) `NULL`
- D) пустую строку

<details><summary>Ответ</summary>

**C.** Сравнение с `NULL` ничего не найдёт.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт, если скалярный подзапрос вернул две строки?

- A) ошибка
- B) берётся первая
- C) берётся последняя
- D) `NULL`

<details><summary>Ответ</summary>

**A.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Для чего нужен `EXISTS`?

- A) сортировки
- B) подсчёта строк
- C) объединения таблиц
- D) проверки наличия строк

<details><summary>Ответ</summary>

**D.** Содержимое `SELECT` неважно.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что даёт `WITH name AS (...)`?

- A) индекс
- B) именованный подзапрос
- C) новую таблицу в базе
- D) транзакцию

<details><summary>Ответ</summary>

**B.** Живёт только в одном запросе.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что значит «коррелированный» подзапрос?

- A) медленный
- B) с индексом
- C) ссылающийся на внешнюю строку
- D) рекурсивный

<details><summary>Ответ</summary>

**C.** Логически для каждой строки.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Почему `NOT IN` опасен?

- A) всегда медленный
- B) при `NULL` в подзапросе результат пуст
- C) не работает с числами
- D) меняет данные

<details><summary>Ответ</summary>

**B.** Используйте `NOT EXISTS`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Из каких частей состоит рекурсивный CTE?

- A) индекс и таблица
- B) только `UNION`
- C) запрос и его копия
- D) якорь и рекурсивная часть

<details><summary>Ответ</summary>

**D.** Соединены `UNION [ALL]`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем помогает `CYCLE`?

- A) останавливает обход при повторе ключа
- B) ускоряет запрос
- C) убирает `NULL`
- D) создаёт индекс

<details><summary>Ответ</summary>

**A.** PostgreSQL 14+.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Для чего `LEFT JOIN LATERAL ... ON true`?

- A) для удаления дублей
- B) для сортировки
- C) для зависимого подзапроса с сохранением левых строк
- D) для блокировки

<details><summary>Ответ</summary>

**C.** Top-N на группу.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Сколько раз выполнится `WITH d AS (DELETE ...)` без чтения `d`?

- A) ни разу
- B) один раз
- C) по разу на строку
- D) зависит от плана

<details><summary>Ответ</summary>

**B.** Изменяющие CTE выполняются всегда.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Во что планировщик превращает `NOT EXISTS`?

- A) сортировку
- B) индекс
- C) хеш-агрегат
- D) анти-соединение

<details><summary>Ответ</summary>

**D.** А `NOT IN` так преобразовать нельзя.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делает `MATERIALIZED`?

- A) запрещает встраивание CTE, вычисляет его отдельно
- B) создаёт таблицу
- C) добавляет кэш
- D) ускоряет индекс

<details><summary>Ответ</summary>

**A.** В плане — `CTE Scan`.
→ [Экспертная](expert.ru.md)

</details>

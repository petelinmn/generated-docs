---
title: "Квиз: оконные функции"
lang: ru
track: sql
kind: module
doc: quiz
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
status: draft
updated: 2026-12-15
---

# Квиз: оконные функции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Схлопывает ли оконная функция строки?

- A) да, как `GROUP BY`
- B) нет
- C) только с `PARTITION BY`
- D) только с `DISTINCT`

<details><summary>Ответ</summary>

**B.** Каждая строка остаётся.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `PARTITION BY region`?

- A) сортирует
- B) удаляет дубли
- C) соединяет таблицы
- D) делит строки на независимые группы

<details><summary>Ответ</summary>

**D.** Окно считается внутри группы.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 У двух строк равный ключ. `rank` даст...

- A) одинаковый ранг, затем пропуск
- B) разные ранги
- C) ошибку
- D) `NULL`

<details><summary>Ответ</summary>

**A.** 1, 1, 3.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как отфильтровать по результату `row_number()`?

- A) в `WHERE` той же команды
- B) в `GROUP BY`
- C) через подзапрос или CTE
- D) нельзя

<details><summary>Ответ</summary>

**C.** Окна вычисляются после `WHERE`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Для чего `lag(x)`?

- A) значение следующей строки
- B) значение предыдущей строки
- C) сумма
- D) среднее

<details><summary>Ответ</summary>

**B.** `lead` — наоборот.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Рамка по умолчанию при `ORDER BY`:

- A) вся партиция
- B) только текущая строка
- C) `RANGE` от начала до текущей строки (с peers)
- D) одна предыдущая строка

<details><summary>Ответ</summary>

**C.** Поэтому равные ключи считаются вместе.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что покажет `last_value(x) OVER (ORDER BY d)` с рамкой по умолчанию?

- A) текущее значение
- B) последнее в партиции
- C) `NULL`
- D) первое

<details><summary>Ответ</summary>

**A.** Рамка кончается на текущей строке.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как посчитать скользящее среднее по трём строкам?

- A) `avg() OVER ()`
- B) `GROUP BY`
- C) `lag` трижды в `WHERE`
- D) `avg() OVER (ORDER BY d ROWS BETWEEN 2 PRECEDING AND CURRENT ROW)`

<details><summary>Ответ</summary>

**D.** Рамка из трёх строк.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что делает `DISTINCT ON (region)`?

- A) убирает все дубли
- B) оставляет первую строку каждого региона по `ORDER BY`
- C) считает регионы
- D) сортирует по убыванию

<details><summary>Ответ</summary>

**B.** Расширение PostgreSQL.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Есть ли в PostgreSQL 17 `QUALIFY`?

- A) да
- B) только в `jsonb`
- C) нет, нужен подзапрос
- D) только в `WITH`

<details><summary>Ответ</summary>

**C.** Проверено: syntax error.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что выполняется раньше: оконные функции или `WHERE`?

- A) оконные функции
- B) одновременно
- C) зависит от плана
- D) `WHERE`

<details><summary>Ответ</summary>

**D.** Окна — после `WHERE`/`GROUP BY`/`HAVING`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Когда допустим `RANGE` со смещением?

- A) при одном ключе сортировки подходящего типа
- B) всегда
- C) только для строк
- D) только без `ORDER BY`

<details><summary>Ответ</summary>

**A.** Числовой, дата/время или интервал.
→ [Экспертная](expert.ru.md)

</details>

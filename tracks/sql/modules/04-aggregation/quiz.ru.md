---
title: "Квиз: агрегация"
lang: ru
track: sql
kind: module
doc: quiz
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
status: draft
updated: 2026-12-15
---

# Квиз: агрегация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что считает `count(*)`?

- A) непустые значения
- B) все строки
- C) уникальные значения
- D) столбцы

<details><summary>Ответ</summary>

**B.** 8 строк в примере.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что фильтрует `HAVING`?

- A) строки до группировки
- B) столбцы
- C) таблицы
- D) группы после агрегации

<details><summary>Ответ</summary>

**D.** По значению агрегата.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что нужно, чтобы выбрать столбец рядом с агрегатом?

- A) включить его в `GROUP BY`
- B) ничего
- C) `DISTINCT`
- D) `LIMIT`

<details><summary>Ответ</summary>

**A.** Иначе ошибка.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как посчитать число различных продуктов?

- A) `count(product)`
- B) `sum(product)`
- C) `count(DISTINCT product)`
- D) `distinct(product)`

<details><summary>Ответ</summary>

**C.** Результат 3.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Пропускает ли `sum` значения `NULL`?

- A) нет
- B) да
- C) только `avg`
- D) ошибка

<details><summary>Ответ</summary>

**B.** Все агрегаты, кроме `count(*)`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что вернёт `sum(x)` без `GROUP BY` по пустому набору?

- A) ноль строк
- B) 0
- C) одну строку с `NULL`
- D) ошибку

<details><summary>Ответ</summary>

**C.** Проверено.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Для чего `FILTER (WHERE ...)`?

- A) условный агрегат
- B) сортировка
- C) соединение
- D) индекс

<details><summary>Ответ</summary>

**A.** Сводные таблицы.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как отличить итоговый `NULL` в `ROLLUP`?

- A) по порядку
- B) по типу
- C) по длине
- D) функцией `GROUPING()`

<details><summary>Ответ</summary>

**D.** 1 = агрегированный столбец.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что делает `CUBE (a, b)`?

- A) только `a`
- B) все комбинации группировки
- C) сортирует
- D) соединяет

<details><summary>Ответ</summary>

**B.** 14 строк в примере.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Чему равна медиана 8 значений?

- A) среднему арифметическому всех
- B) максимуму
- C) среднему двух центральных (`percentile_cont`)
- D) минимуму

<details><summary>Ответ</summary>

**C.** 3.5 в примере.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Какой план используется для `ROLLUP`?

- A) Seq Scan
- B) Index Scan
- C) Hash Join
- D) `MixedAggregate`/`GroupAggregate`

<details><summary>Ответ</summary>

**D.** Несколько уровней за проход.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Можно ли выбрать столбец без агрегата при группировке по PK?

- A) да, он функционально зависит от ключа
- B) нет никогда
- C) только для `text`
- D) только в `HAVING`

<details><summary>Ответ</summary>

**A.** PostgreSQL знает зависимость.
→ [Экспертная](expert.ru.md)

</details>

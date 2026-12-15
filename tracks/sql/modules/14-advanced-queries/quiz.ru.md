---
title: "Квиз: продвинутые запросы"
lang: ru
track: sql
kind: module
doc: quiz
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
status: draft
updated: 2026-12-15
---

# Квиз: продвинутые запросы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как получить топ-2 в каждой категории?

- A) `LIMIT 2`
- B) `GROUP BY` с `max`
- C) `row_number()` по категории и фильтр `rn <= 2`
- D) `DISTINCT`

<details><summary>Ответ</summary>

**C.** Или `LATERAL ... LIMIT 2`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Чем строят pivot в PostgreSQL?

- A) условная агрегация с `FILTER`
- B) оператор `PIVOT`
- C) `UNION`
- D) `TRUNCATE`

<details><summary>Ответ</summary>

**A.** Оператора `PIVOT` нет.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт `row_number() ... rn > 1` при дедупликации?

- A) самые свежие записи
- B) уникальные значения
- C) все записи
- D) лишние дубликаты

<details><summary>Ответ</summary>

**D.** Удаляем их.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Чем отличаются `percentile_cont` и `percentile_disc`?

- A) ничем
- B) `cont` интерполирует, `disc` берёт существующее значение
- C) `disc` быстрее на порядок
- D) `cont` только для дат

<details><summary>Ответ</summary>

**B.** 15 против 10 в примере.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Как вывести дни без событий?

- A) `GROUP BY` дней
- B) `DISTINCT`
- C) календарь `generate_series` и `LEFT JOIN`
- D) `UNION ALL`

<details><summary>Ответ</summary>

**C.** Иначе пустых дней нет в данных.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что постоянно внутри серии подряд идущих дней?

- A) сама дата
- B) разность даты и `row_number`
- C) число строк
- D) сумма

<details><summary>Ответ</summary>

**B.** Это ключ группы.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как нумеруют сессии после `lag`?

- A) `rank()`
- B) `count(*)`
- C) `LIMIT`
- D) накопительной суммой меток начала

<details><summary>Ответ</summary>

**D.** `sum() OVER (ORDER BY ts)`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Когда `LATERAL` лучше `row_number()` для top-N?

- A) есть индекс и мало групп
- B) всегда
- C) никогда
- D) если нет `ORDER BY`

<details><summary>Ответ</summary>

**A.** Один индексный запрос на группу.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что опасно в рекурсивном обходе графа с циклом?

- A) ничего
- B) он слишком быстрый
- C) бесконечная рекурсия
- D) он удалит данные

<details><summary>Ответ</summary>

**C.** Нужны `CYCLE` или проверка пути.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что делает `LEFT JOIN` к календарю при пропуске?

- A) пропускает день
- B) оставляет день с `NULL`
- C) падает
- D) дублирует

<details><summary>Ответ</summary>

**B.** Затем `coalesce`.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Почему `jsonb_build_object` вернул `items` до `category`?

- A) ошибка PostgreSQL
- B) из-за сортировки по алфавиту
- C) из-за индекса
- D) `jsonb` упорядочивает ключи по длине и значению

<details><summary>Ответ</summary>

**D.** `json` сохраняет порядок вставки.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что ломает приём `date - row_number()`?

- A) несколько строк на один день
- B) разные пользователи
- C) индекс
- D) `NULL` в других столбцах

<details><summary>Ответ</summary>

**A.** Нужен `DISTINCT` по дню.
→ [Экспертная](expert.ru.md)

</details>

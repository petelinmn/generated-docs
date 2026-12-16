---
title: "Квиз: планы выполнения"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
status: draft
updated: 2026-12-16
---

# Квиз: планы выполнения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 С какого шага начинают читать план?

- A) С самого вложенного
- B) Всегда с `Id = 0`
- C) С последнего по номеру
- D) Порядок не важен

<details><summary>Ответ</summary>

**A.** Данные идут от вложенных шагов к корню.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что показывает `Rows` в `EXPLAIN PLAN`?

- A) Время
- B) Оценку
- C) Факт
- D) Число блоков

<details><summary>Ответ</summary>

**B.** Факт есть только в статистике выполнения.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что такое `HASH JOIN`?

- A) Сортировка
- B) Шифрование
- C) Соединение через хеш-таблицу
- D) Поиск по индексу

<details><summary>Ответ</summary>

**C.** Хеш строится по меньшему набору.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Звёздочка у номера шага значит…

- A) Шаг дорогой
- B) Ошибка
- C) Параллельность
- D) У шага есть предикаты

<details><summary>Ответ</summary>

**D.** Они перечислены под таблицей плана.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как увидеть фактическое число строк?

- A) `GATHER_PLAN_STATISTICS` и `ALLSTATS LAST`
- B) `EXPLAIN PLAN`
- C) `SET TIMING ON`
- D) Только через AWR

<details><summary>Ответ</summary>

**A.** Нужна статистика выполнения.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 `DISPLAY_CURSOR` вывел `DBMS_OUTPUT.GET_LINES`. Почему?

- A) Ошибка плана
- B) Включён `SERVEROUTPUT`
- C) Нет прав
- D) Запрос закэширован

<details><summary>Ответ</summary>

**B.** SQL\*Plus выполнил свой вызов после запроса.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что выбрать для 10 строк слева и индекса справа?

- A) Cartesian
- B) Merge join всегда
- C) Nested loops
- D) Hash join

<details><summary>Ответ</summary>

**C.** 10 поисков дешевле полного чтения.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Во что превратился `NOT EXISTS`?

- A) `UNION`
- B) Цикл в PL/SQL
- C) `SORT JOIN`
- D) `HASH JOIN ANTI`

<details><summary>Ответ</summary>

**D.** Оптимизатор преобразует подзапрос.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 `E-Rows 20`, `Starts 10`, `A-Rows 200`. Оценка…

- A) точна
- B) в 10 раз занижена
- C) в 10 раз завышена
- D) неизвестна

<details><summary>Ответ</summary>

**A.** 20 × 10 = 200.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему план из `EXPLAIN PLAN` может не совпасть с реальным?

- A) Он всегда совпадает
- B) Нет значений связанных переменных и адаптации
- C) Он старше
- D) Читает другую базу

<details><summary>Ответ</summary>

**B.** Это отдельный разбор.
→ [Экспертная](expert.ru.md)

</details>

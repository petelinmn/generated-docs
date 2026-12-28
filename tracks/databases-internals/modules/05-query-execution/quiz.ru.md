---
title: "Квиз: выполнение запросов"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
status: draft
updated: 2026-12-28
---

# Квиз: выполнение запросов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой этап заменяет представление его определением?

- A) разбор
- B) выполнение
- C) переписывание
- D) планирование

<details><summary>Ответ</summary>

**C.** Поэтому у представления нет плана.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что возвращает `next()` у оператора?

- A) следующую строку или `None`
- B) все строки
- C) стоимость
- D) номер страницы

<details><summary>Ответ</summary>

**A.** Pull-модель.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько строк прочитал `Scan` под `Limit 5` по чётным числам из миллиона?

- A) 1 000 000
- B) 5
- C) 500 000
- D) 9

<details><summary>Ответ</summary>

**D.** Ленивость.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какой оператор блокирует конвейер?

- A) Filter
- B) Sort
- C) Project
- D) Limit

<details><summary>Ответ</summary>

**B.** Нужен весь вход.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что показал `Materialize` с `loops=50`?

- A) 50 чтений таблицы
- B) внутренняя сторона запомнена и повторно отдавалась
- C) сортировку 50 строк
- D) ошибку планировщика

<details><summary>Ответ</summary>

**B.** Запрос к `users` выполнился один раз.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что значит `Batches: 1` у `HashAggregate`?

- A) один поток
- B) одна группа
- C) один индекс
- D) хеш-таблица поместилась в память

<details><summary>Ответ</summary>

**D.** Иначе данные сбрасываются на диск.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему векторизованное выполнение быстрее?

- A) накладные расходы вызова делятся на пачку
- B) используется диск
- C) нет блокирующих операторов
- D) меньше данных

<details><summary>Ответ</summary>

**A.** около 5× в разобранном примере.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 При каком числе таблиц включается генетический оптимизатор по умолчанию?

- A) 8
- B) 10
- C) 12
- D) 20

<details><summary>Ответ</summary>

**C.** `geqo_threshold = 12`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Сколько стоит `Seq Scan` с одним условием на строку (636 страниц, 100 000 строк)?

- A) 1636
- B) 1886
- C) 2637
- D) 636

<details><summary>Ответ</summary>

**B.** 1636 + 100 000 × 0,0025.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что строит планировщик перед выбором плана?

- A) байт-код
- B) индексы
- C) страницы
- D) пути (paths) со стоимостями

<details><summary>Ответ</summary>

**D.** Путь превращается в план.
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как представление реализовано в PostgreSQL?

- A) правило `_RETURN`, раскрывающееся в подзапрос
- B) отдельной таблицей
- C) индексом
- D) кешем результата

<details><summary>Ответ</summary>

**A.** Затем pull-up.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Зачем `LIMIT` влияет на выбор плана?

- A) ограничивает память
- B) отключает индексы
- C) учитывается стартовая стоимость
- D) запрещает сортировку

<details><summary>Ответ</summary>

**C.** Первые строки важнее полной стоимости.
→ [Экспертная](expert.ru.md)

</details>

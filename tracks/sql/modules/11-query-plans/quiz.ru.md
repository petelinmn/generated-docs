---
title: "Квиз: планы запросов"
lang: ru
track: sql
kind: module
doc: quiz
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
status: draft
updated: 2026-12-15
---

# Квиз: планы запросов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Выполняет ли запрос обычный `EXPLAIN`?

- A) да
- B) нет
- C) только `SELECT`
- D) только с индексом

<details><summary>Ответ</summary>

**B.** Только строит план.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что показывает `Rows Removed by Filter`?

- A) удалённые из таблицы строки
- B) строки с ошибкой
- C) дубликаты
- D) строки, прочитанные и отброшенные фильтром

<details><summary>Ответ</summary>

**D.** Сигнал: возможно нужен индекс.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какие числа сравнивают в первую очередь?

- A) `rows` и `actual rows`
- B) `cost` и `width`
- C) `loops` и `Buffers`
- D) `width` и `rows`

<details><summary>Ответ</summary>

**A.** Оценка против факта.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как читать дерево плана?

- A) сверху вниз по порядку
- B) только корень
- C) от листьев (вложенные узлы) к корню
- D) в алфавитном порядке

<details><summary>Ответ</summary>

**C.** Листья отдают строки родителям.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Как безопасно измерить `DELETE` через `EXPLAIN ANALYZE`?

- A) нельзя
- B) в транзакции с `ROLLBACK`
- C) только на копии сервера
- D) добавив `LIMIT`

<details><summary>Ответ</summary>

**B.** Проверено: 100 000 строк после отката.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Какой алгоритм соединения подходит для 19 внешних строк и индекса на внутренней таблице?

- A) Hash Join
- B) Merge Join
- C) Nested Loop
- D) `Seq Scan`

<details><summary>Ответ</summary>

**C.** Именно его выбрал планировщик.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему `zip = 'Z7' AND city = 'C7'` оценено в 1 строку вместо 100?

- A) условия считаются независимыми
- B) индекс повреждён
- C) `ANALYZE` не запускали
- D) столбцы текстовые

<details><summary>Ответ</summary>

**A.** Нужен `CREATE STATISTICS`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что означает `Sort Method: external merge Disk`?

- A) сортировка по индексу
- B) параллельная сортировка
- C) сортировка не нужна
- D) данные не поместились в `work_mem`

<details><summary>Ответ</summary>

**D.** Увеличьте `work_mem` осторожно.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что даёт индекс `(customer_id, created DESC)` для «последнего заказа»?

- A) ускоряет `INSERT`
- B) убирает сортировку и читает одну строку
- C) удаляет дубли
- D) делает запрос параллельным

<details><summary>Ответ</summary>

**B.** План `Limit → Index Scan`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Для чего служит `Memoize`?

- A) сортировка
- B) кэш статистики
- C) кэш результатов поиска во внутренней стороне Nested Loop
- D) журнал

<details><summary>Ответ</summary>

**C.** `Hits` и `Misses` в плане.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что означают две цифры в `cost=a..b`?

- A) минимум и максимум времени
- B) строки и ширина
- C) чтение и запись
- D) стартовая и полная стоимость

<details><summary>Ответ</summary>

**D.** В условных единицах.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему при `loops=N` нужно умножать?

- A) `actual rows` и время даны на один проход узла
- B) время указано в минутах
- C) `rows` — это оценка
- D) `loops` — это потоки

<details><summary>Ответ</summary>

**A.** Итог — произведение.
→ [Экспертная](expert.ru.md)

</details>

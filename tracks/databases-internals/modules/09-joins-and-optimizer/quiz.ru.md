---
title: "Квиз: соединения и оптимизатор"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
status: draft
updated: 2026-12-28
---

# Квиз: соединения и оптимизатор

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько сравнений сделали вложенные циклы на 2000 × 500 строк?

- A) около 2500
- B) 1 000 000
- C) 500
- D) 2000

<details><summary>Ответ</summary>

**B.** Перебор всех пар `N × M`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой алгоритм выбрал PostgreSQL для соединения большого числа отфильтрованных заказов с клиентами?

- A) вложенные циклы
- B) слияние
- C) перекрёстное произведение
- D) хеш-соединение

<details><summary>Ответ</summary>

**D.** Стоимость хеша 4320 ниже, чем у слияния (4596) и вложенного цикла (4467). См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Почему для `status = 'done'` выбран `Seq Scan`?

- A) условие выбирает ~99% строк, индекс невыгоден
- B) индекса нет
- C) индекс сломан
- D) `Seq Scan` быстрее всегда

<details><summary>Ответ</summary>

**A.** Индекс эффективен при малой доле строк. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что хранит `pg_stats` для столбца?

- A) сами строки
- B) план запроса
- C) число различных значений, частые значения и их доли
- D) размер файла

<details><summary>Ответ</summary>

**C.** Статистика собирается `ANALYZE` по выборке. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему оценка для `city = 7 AND zip = 1007` была 8, а факт — 400?

- A) статистика устарела
- B) предположение о независимости условий
- C) индекс отсутствует
- D) ошибка округления

<details><summary>Ответ</summary>

**B.** `zip` определяется `city`; произведение избирательностей занижает. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что исправило оценку до 400?

- A) `VACUUM`
- B) увеличение `work_mem`
- C) индекс по `zip`
- D) `CREATE STATISTICS … (dependencies)` и `ANALYZE`

<details><summary>Ответ</summary>

**D.** Расширенная статистика хранит зависимость столбцов. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Во сколько раз худший порядок соединений дороже лучшего в примере?

- A) ≈ 100
- B) в 2
- C) одинаково
- D) в 10 000

<details><summary>Ответ</summary>

**A.** `ABCDE` против `CBDEA`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какой план оказался лучше левоглубокого в разобранном примере?

- A) любой левоглубокий
- B) без соединений
- C) кустистый `((D x E) x (C x (A x B)))`
- D) перекрёстное произведение

<details><summary>Ответ</summary>

**C.** Стоимость 422 000 против 802 000. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что произошло со стоимостью при `join_collapse_limit = 1` и неудачном порядке `JOIN`?

- A) не изменилась
- B) выросла с 726 до 4659
- C) упала
- D) план не построился

<details><summary>Ответ</summary>

**B.** Сначала соединились две большие таблицы. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Почему ошибки оценки опасны именно для соединений?

- A) соединения не используют статистику
- B) они дают только неточный порядок
- C) они не влияют на выбор алгоритма
- D) ошибки накапливаются при каждом соединении цепочки

<details><summary>Ответ</summary>

**D.** Оценка размера соединения умножается по цепочке. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что делает хеш-соединение, когда таблица не помещается в `work_mem`?

- A) работает порциями (batches) через файлы на диске
- B) отменяет запрос
- C) переходит на вложенный цикл без индекса
- D) игнорирует `work_mem`

<details><summary>Ответ</summary>

**A.** В плане `Batches > 1`. ⚠️ по документации. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Когда `NOT IN` не превращается в антисоединение?

- A) никогда
- B) когда есть индекс
- C) когда подзапрос может вернуть `NULL`
- D) когда таблица мала

<details><summary>Ответ</summary>

**C.** Трёхзначная логика меняет семантику; безопаснее `NOT EXISTS`. ⚠️ по документации. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

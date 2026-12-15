---
title: "Квиз: другие индексные структуры"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
status: draft
updated: 2026-12-15
---

# Квиз: другие индексные структуры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какие условия обслуживает хеш-индекс?

- A) любые
- B) только равенство
- C) только диапазоны
- D) только сортировку

<details><summary>Ответ</summary>

**B.** У хешей нет порядка. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как bitmap-индекс решает `A AND B`?

- A) перебором строк
- B) сортировкой
- C) хеш-соединением
- D) побитовым AND двух масок

<details><summary>Ответ</summary>

**D.** 8467 строк, как при полном переборе. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что хранит инвертированный индекс?

- A) для каждого термина список документов
- B) для каждого документа список страниц
- C) только хеши документов
- D) порядок строк

<details><summary>Ответ</summary>

**A.** Posting list. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Во что превращается слово `queries` в `tsvector` английской конфигурации?

- A) queries
- B) query
- C) queri
- D) Queries

<details><summary>Ответ</summary>

**C.** Стемминг. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Куда сначала попадают новые записи GIN при `fastupdate`?

- A) сразу в дерево
- B) в очередь ожидания
- C) в WAL только
- D) в таблицу

<details><summary>Ответ</summary>

**B.** 1 страница и 50 записей до `VACUUM`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что нужно для `LIKE '%7alph%'` с индексом?

- A) B-дерево
- B) hash
- C) BRIN
- D) GIN/GiST с `pg_trgm`

<details><summary>Ответ</summary>

**D.** `gin_trgm_ops`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему индекс по ближайшим соседям возможен в GiST, но не в B-дереве?

- A) GiST упорядочивает обход по расстоянию до области
- B) B-дерево медленнее
- C) GiST хранит хеши
- D) в B-дереве нет страниц

<details><summary>Ответ</summary>

**A.** `Order By: (p <-> …)` в плане. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что отклонила вставка брони `[11:30, 12:30)` комнаты 1?

- A) `UNIQUE`
- B) `CHECK`
- C) `EXCLUDE USING gist`
- D) внешний ключ

<details><summary>Ответ</summary>

**C.** Пересечение с `[10:00, 12:00)`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Во сколько примерно раз BRIN был меньше B-дерева на 500 000 меток?

- A) в 2
- B) в 450
- C) в 5
- D) одинаково

<details><summary>Ответ</summary>

**B.** 24 kB и 11 MB. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Когда BRIN бесполезен?

- A) всегда
- B) на малых таблицах
- C) когда значения не коррелируют с физическим порядком
- D) на числах

<details><summary>Ответ</summary>

**C.** На перемешанной копии план — последовательное чтение. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Какие ошибки возможны у фильтра Блума?

- A) ложноположительные, но не ложноотрицательные
- B) ложноотрицательные
- C) оба вида
- D) никаких

<details><summary>Ответ</summary>

**A.** Поэтому план с `Recheck Cond`. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему индекс по выражению `to_tsvector('english', body)` не сработает при `to_tsvector('simple', body)` в запросе?

- A) регистр
- B) версия
- C) размер
- D) выражение в запросе должно совпадать с индексом, включая конфигурацию

<details><summary>Ответ</summary>

**D.** Конфигурация часть выражения. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

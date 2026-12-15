---
title: "Квиз: индексы"
lang: ru
track: sql
kind: module
doc: quiz
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
status: draft
updated: 2026-12-15
---

# Квиз: индексы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что читает `Seq Scan`?

- A) только индекс
- B) всю таблицу
- C) одну страницу
- D) кэш

<details><summary>Ответ</summary>

**B.** Поэтому медленен на больших таблицах.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Чем платим за индекс?

- A) ничем
- B) потерей данных
- C) местом и замедлением записи
- D) запретом `SELECT`

<details><summary>Ответ</summary>

**C.** Каждая запись обновляет индексы.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Есть ли индекс у первичного ключа?

- A) да, создаётся автоматически
- B) нет
- C) только у `bigint`
- D) только после `ANALYZE`

<details><summary>Ответ</summary>

**A.** `users_pkey`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как индекс помогает `ORDER BY id LIMIT 3`?

- A) не помогает
- B) шифрует данные
- C) удаляет дубли
- D) данные уже упорядочены, сортировка не нужна

<details><summary>Ответ</summary>

**D.** Проверено планом.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Составной индекс `(country, age)` лучше всего ускоряет...

- A) `age` без `country`
- B) `country` и `country + age`
- C) только `age`
- D) ни один запрос

<details><summary>Ответ</summary>

**B.** Левый префикс.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Почему индекс по `email` не работает для `lower(email) = 'x'`?

- A) индексы не работают со строками
- B) из-за регистра
- C) условие над функцией столбца
- D) потому что нужен `VACUUM`

<details><summary>Ответ</summary>

**C.** Нужен индекс по выражению.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда планировщик предпочтёт `Seq Scan` индексу?

- A) когда условию подходит большая доля таблицы
- B) всегда
- C) когда есть `ORDER BY`
- D) никогда

<details><summary>Ответ</summary>

**A.** `WHERE active`, 90%.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `INCLUDE (country)`?

- A) уникальность `country`
- B) сортировку по `country`
- C) полнотекстовый поиск
- D) покрытие запроса без чтения таблицы

<details><summary>Ответ</summary>

**D.** `Heap Fetches: 0`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какой индекс подходит для `tags @> ARRAY['vip']`?

- A) BRIN
- B) GIN
- C) Hash
- D) обычный B-tree по `id`

<details><summary>Ответ</summary>

**B.** Инвертированный индекс.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Чем `CONCURRENTLY` лучше обычного `CREATE INDEX` на рабочей таблице?

- A) быстрее
- B) создаёт два индекса
- C) не блокирует запись
- D) не требует места

<details><summary>Ответ</summary>

**C.** Но медленнее и не в транзакции.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что нужно для `Index Only Scan` без обращения к таблице?

- A) `ANALYZE` после каждого запроса
- B) уникальный индекс
- C) `LIMIT`
- D) все столбцы в индексе и карта видимости от `VACUUM`

<details><summary>Ответ</summary>

**D.** Иначе `Heap Fetches`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему после `Bitmap Heap Scan` может понадобиться `Sort`?

- A) порядок индекса теряется: строки читаются по страницам
- B) индекс повреждён
- C) ошибка статистики
- D) bitmap сортирует сам

<details><summary>Ответ</summary>

**A.** Видно в последнем плане раздела «Сортировка».
→ [Экспертная](expert.ru.md)

</details>

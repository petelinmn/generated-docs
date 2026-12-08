---
title: "Квиз: изменение данных и движки семейства MergeTree"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: изменение данных и движки семейства MergeTree

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `ALTER TABLE t UPDATE` по умолчанию?

a) меняет строку на месте / changes the row in place
b) запускает фоновое переписывание частей / starts a background rewrite of parts
c) блокирует таблицу до конца / locks the table until done

<details><summary>Ответ</summary>

**b.** Части неизменяемы, команда возвращается сразу, таблица не блокируется.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```sql
CREATE TABLE q (id UInt8, ver UInt8) ENGINE = ReplacingMergeTree(ver) ORDER BY id;
INSERT INTO q VALUES (1, 1);
INSERT INTO q VALUES (1, 2), (2, 1);
SELECT count() AS rows, uniqExact(id) AS ids FROM q FINAL;
```

<details><summary>Ответ</summary>

`2, 2`: `FINAL` оставляет по одной строке на ключ.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие строки `ReplacingMergeTree` считает версиями одной?

a) с одинаковым `PRIMARY KEY` / with the same `PRIMARY KEY`
b) с одинаковым `ORDER BY` / with the same `ORDER BY`
c) полностью одинаковые / fully identical

<details><summary>Ответ</summary>

**b.** Ключ дедупликации — ключ сортировки; `PRIMARY KEY` может быть его префиксом.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой способ самый дешёвый для удаления всех данных за месяц в таблице, партиционированной по месяцу?

a) `ALTER TABLE DELETE`
b) `DELETE FROM`
c) `DROP PARTITION`

<details><summary>Ответ</summary>

**c.** Части удаляются целиком без переписывания.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что видно сразу после `DELETE FROM`?

a) строк нет в запросах, но место занято / rows are gone from queries but still take space
b) строки видны до слияния / rows stay visible until a merge
c) место освобождено / the space is freed

<details><summary>Ответ</summary>

**a.** Строки помечены маской; физически уходят при слияниях.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно таблице для легковесного `UPDATE`?

a) колонка версии / a version column
b) настройки `enable_block_number_column` и `enable_block_offset_column` / the `enable_block_number_column` and `enable_block_offset_column` settings
c) движок `ReplacingMergeTree` / the `ReplacingMergeTree` engine

<details><summary>Ответ</summary>

**b.** Заплатки адресуют строки через эти служебные колонки; движок может быть обычным `MergeTree`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: `ReplacingMergeTree(ver) PARTITION BY toDate(updated_at) ORDER BY user_id`.

<details><summary>Ответ</summary>

Новая версия попадает в партицию другого дня и никогда не сольётся со старой. Партиционировать нужно по неизменяемому полю (или не партиционировать).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Асинхронная мутация содержит выражение, падающее на одной строке. Что увидит клиент?

a) ошибку / an error
b) успех, а мутация застрянет / success, while the mutation gets stuck
c) успех, строка пропущена / success with the row skipped

<details><summary>Ответ</summary>

**b.** Причина видна только в `system.mutations`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `OPTIMIZE FINAL` по расписанию — плохая замена `FINAL`?

<details><summary>Ответ</summary>

Он переписывает партиции целиком (дорого по диску и CPU), а дубли, вставленные после него, всё равно видны до следующего запуска.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: заказы из PostgreSQL реплицируются в ClickHouse потоком изменений (вставки, обновления, удаления). Спроектируй таблицу и чтение.

<details><summary>Ключевые пункты ответа</summary>

- `ReplacingMergeTree(version, is_deleted)`, `ORDER BY` по ключу заказа (с неизменяемым префиксом для фильтров).
- Версия — позиция изменения в журнале источника, а не часы приложения.
- Партиции только по неизменяемому полю, например дате создания.
- Читать с `FINAL` (или представление с `FINAL`), фильтруя по префиксу ключа.
- Для агрегатов учесть, что материализованное представление увидит все версии.

→ [Экспертная теория](expert.ru.md)

</details>

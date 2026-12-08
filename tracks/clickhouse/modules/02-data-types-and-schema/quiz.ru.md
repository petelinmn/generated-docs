---
title: "Квиз: типы данных и схема"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Квиз: типы данных и схема

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой тип подходит для суммы платежа?

a) `Float64`
b) `Decimal(12, 2)`
c) `String`

<details><summary>Ответ</summary>

**b.** `Float64` неточен, строку нельзя складывать без преобразования.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что получит пропущенная при вставке колонка `UInt8` без `DEFAULT`?

a) `NULL`
b) `0`
c) ошибку / an error

<details><summary>Ответ</summary>

**b.** Значение по умолчанию типа. `NULL` возможен только у `Nullable`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что верно про `MATERIALIZED`? Выбери все.

a) хранится на диске / stored on disk
b) нельзя вставить явно / cannot be inserted explicitly
c) входит в `SELECT *` / included in `SELECT *`

<details><summary>Ответ</summary>

**a, b.** В `SELECT *` она по умолчанию не входит.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет код?

```sql
CREATE TABLE a (id UInt8, n UInt8, s String) ENGINE = MergeTree ORDER BY id;
INSERT INTO a (id) VALUES (1);
SELECT n, s = '', isNull(n) FROM a;
```

<details><summary>Ответ</summary>

`0`, `1`, `0`: число получило ноль, строка пуста, `NULL` нет.

→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Для какой колонки полезен `LowCardinality`?

a) идентификатор запроса / request id
b) код страны / country code
c) время с миллисекундами / time with milliseconds

<details><summary>Ответ</summary>

**b.** Значений немного. Идентификаторы и метки времени почти уникальны: словарь только мешает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет код?

```sql
SELECT toUInt8(260) AS a, accurateCastOrNull(260, 'UInt8') AS b;
```

<details><summary>Ответ</summary>

`4` и `NULL`: обычное преобразование берёт по модулю 256, точное отказывается.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: `birthday Date` в таблице клиентов.

<details><summary>Ответ</summary>

`Date` начинается с 1970 года: более ранние даты прижмутся к 1970-01-01. Нужен `Date32`.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `SELECT data.user.id FROM t` для строки без этого пути вернёт…

a) ошибку / an error
b) `NULL`
c) `0`

<details><summary>Ответ</summary>

**b.** Отсутствующий путь `JSON` даёт `NULL`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему две суммы одной колонки `Float64` могут различаться в последних знаках?

<details><summary>Ответ</summary>

Сложение чисел с плавающей точкой не ассоциативно, а при параллельной агрегации порядок сложения меняется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: таблица логов объявлена как `(ts String, level String, user_id String, payload String)`. Как переделаешь и как проверишь выигрыш?

<details><summary>Ключевые пункты ответа</summary>

- `ts` — `DateTime64(3, 'UTC')` с `CODEC(DoubleDelta, ZSTD)` (проверить на данных).
- `level` — `LowCardinality(String)`; `user_id` — числовой тип или `UUID`.
- `payload` — `JSON`, а часто используемые поля вынести в колонки.
- Загрузить выборку в обе схемы и сравнить `system.columns`, время запросов и вставки.

→ [Экспертная теория](expert.ru.md)

</details>

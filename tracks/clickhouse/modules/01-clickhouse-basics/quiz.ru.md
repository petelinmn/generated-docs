---
title: "Квиз: основы ClickHouse"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: основы ClickHouse

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что читает запрос `SELECT sum(price) FROM orders` в колоночной таблице из 50 колонок?

a) все строки целиком / whole rows
b) только колонку `price` / only the `price` column
c) только первичный ключ / only the primary key

<details><summary>Ответ</summary>

**b.** Колонки хранятся отдельно. Целые строки читает построчная база, а ключ не содержит сумм цен.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой порт использует HTTP-интерфейс по умолчанию?

a) 9000
b) 8123
c) 5432

<details><summary>Ответ</summary>

**b.** 9000 — нативный протокол, 5432 — PostgreSQL.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Гарантирует ли `ORDER BY` в `CREATE TABLE` порядок результата `SELECT`?

a) да / yes
b) нет / no
c) только на одном сервере / only on a single server

<details><summary>Ответ</summary>

**b.** Это порядок хранения внутри части. Частей и потоков несколько, поэтому порядок задают в самом запросе.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет код?

```sql
CREATE TABLE k (id UInt8) ENGINE = MergeTree PRIMARY KEY id;
INSERT INTO k VALUES (5);
INSERT INTO k VALUES (5);
SELECT count() FROM k;
```

<details><summary>Ответ</summary>

`2`. Первичный ключ не запрещает дубликаты: обе вставки сохранились.

→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что выведет код?

```sql
CREATE TABLE q (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO q VALUES (257);
SELECT x FROM q;
```

<details><summary>Ответ</summary>

`1`: значение берётся по модулю 256, ошибки нет.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что верно про асинхронные вставки в 26.8? Выбери все.

a) включены по умолчанию / on by default
b) клиент по умолчанию ждёт записи / by default the client waits for the write
c) делают дубликаты невозможными / make duplicates impossible
d) отменяют пользу крупных пакетов / remove the benefit of large batches

<details><summary>Ответ</summary>

**a, b.** Дедупликацию они не гарантируют, а крупные пакеты по-прежнему эффективнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: `client.query(f"SELECT * FROM t WHERE name = '{name}'")`.

<details><summary>Ответ</summary>

Внедрение SQL и поломка на кавычке в имени. Нужен параметр `{name:String}` и словарь `parameters`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `SELECT min(number) FROM numbers(10) WHERE number > 100`?

a) `NULL`
b) `0`
c) пустой результат / an empty result

<details><summary>Ответ</summary>

**b.** Агрегат без `GROUP BY` всегда даёт строку, а для пустого набора `min` возвращает значение по умолчанию типа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `SELECT price * 100 AS price FROM p WHERE price > 1000` находит строки с ценой больше 10?

<details><summary>Ответ</summary>

Имя `price` в `WHERE` разрешается в псевдоним, то есть в умноженное значение. Нужно другое имя результата.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: команда хочет перенести всю базу интернет-магазина из PostgreSQL в ClickHouse «ради скорости». Что ответишь?

<details><summary>Ключевые пункты ответа</summary>

- Заказы и платежи требуют транзакций, ограничений и частых изменений строк — это не профиль ClickHouse.
- Ускоряются агрегации по большим объёмам, а не чтение одной записи.
- Разумная схема: PostgreSQL остаётся источником истины, события и копия данных для отчётов уходят в ClickHouse.
- Сначала измерить, что именно медленно: часто хватает [индексов](../../../postgresql/modules/05-indexes/overview.ru.md).

→ [Экспертная теория](expert.ru.md)

</details>

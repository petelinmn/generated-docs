---
title: "09 · Производительность: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Подготовленные запросы

SQLx готовит каждый запрос один раз на соединение и хранит до 100 штук (`statement_cache_capacity`). Повторный вызов отправляет только параметры. Следствия:

- Запрос, собранный из разного текста (`IN ($1, $2, …)` разной длины), каждый раз новый и вытесняет полезные. `= ANY($1)` — один.
- После пяти выполнений PostgreSQL может перейти на общий план, не зависящий от параметров. При неравномерных данных он бывает плох: помогает `plan_cache_mode = force_custom_plan`.
- PgBouncer в режиме транзакций требует версии с поддержкой протокольных подготовленных запросов (1.21+) или `.persistent(false)`.

## Где теряется время

| Место | Как увидеть |
|---|---|
| ожидание соединения | `pool.num_idle()`, время `acquire` |
| обмены | журнал SQLx на уровне `debug`, счётчик запросов |
| работа базы | `pg_stat_statements` |
| блокировки | `pg_stat_activity`, `log_lock_waits` |
| разбор строк в Rust | профилировщик |

Долгие запросы SQLx сам пишет с уровнем `warn`: `log_slow_statements`, по умолчанию от секунды.

## Одновременно на одном соединении нельзя

`join!` двух запросов через пул берёт два соединения, а в транзакции не соберётся: нужна вторая `&mut`. Конвейерной отправки (pipelining) в SQLx нет; она есть в `tokio-postgres` и `diesel-async`: несколько будущих, опрашиваемых вместе, уходят одной пачкой.

## Подвохи

- `fetch_one` без `LIMIT 1` не просит базу остановиться: лишние строки она всё равно готовит.
- Порядок строк при `= ANY($1)` не совпадает с порядком массива: `ORDER BY array_position($1, id)`.
- `count(*)` по большой таблице — полный просмотр: для страницы достаточно «есть ли ещё» через `LIMIT n + 1`.
- Индекс на `lower(email)` не работает для `WHERE email = …`, и наоборот.
- `fetch` потоком держит соединение, пока читатель не закончит: медленный клиент HTTP занимает место в пуле.
- Измерение в отладочной сборке преувеличивает разбор строк.

## Вопросы с собеседований

<details>
<summary>Что такое N+1?</summary>


Запрос за списком и ещё по одному на каждый элемент.


</details>

<details>
<summary>Как исправить N+1 без `JOIN`?</summary>


Второй запрос с `= ANY(ids)` и раскладка в памяти.


</details>

<details>
<summary>Почему вставка по одной медленная?</summary>


Обмен и фиксация на диск на каждую строку.


</details>

<details>
<summary>`UNNEST` или `COPY`?</summary>


`UNNEST` для тысяч строк и `ON CONFLICT`, `COPY` для сотен тысяч.


</details>

<details>
<summary>Как выбрать размер пула?</summary>


От возможностей базы, поделённых между экземплярами; затем измерить.


</details>

<details>
<summary>Чем плох `OFFSET`?</summary>


Прочитанные и отброшенные строки, пропуски и повторы при вставках.


</details>

<details>
<summary>Почему индекс не используется?</summary>


Маленькая таблица, неизбирательное условие, функция над столбцом, другой порядок столбцов.


</details>

<details>
<summary>Что покажет `EXPLAIN` без `ANALYZE`?</summary>


Только предположения планировщика, запрос не выполняется.


</details>

<details>
<summary>Почему `IN` с переменным числом параметров вреден?</summary>


Каждая длина — новый подготовленный запрос.


</details>

<details>
<summary>Как найти самые дорогие запросы?</summary>


`pg_stat_statements` по суммарному времени.


</details>

## Чек-лист code review

- Нет запросов внутри циклов.
- У списков есть предел.
- Новый запрос по большой таблице сопровождается планом.
- Число соединений всех экземпляров меньше предела базы.
- Пакетная запись разбита на разумные части.

## Связанные материалы

- [Основы SQLx](../01-sqlx-basics/overview.ru.md)
- [EXPLAIN и производительность](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md)
- [Стратегии загрузки (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [PostgreSQL: prepared statements](https://www.postgresql.org/docs/17/sql-prepare.html)
- [pg_stat_statements](https://www.postgresql.org/docs/17/pgstatstatements.html)
- [PgConnectOptions](https://docs.rs/sqlx/0.9.1/sqlx/postgres/struct.PgConnectOptions.html)

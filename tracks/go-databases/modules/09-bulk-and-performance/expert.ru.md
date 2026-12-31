---
title: "09 · Массовые операции и производительность: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Массовые операции и производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Как pgx выполняет запросы

| Режим `DefaultQueryExecMode` | Поведение |
|---|---|
| `QueryExecModeCacheStatement` | по умолчанию: готовит запрос и хранит на соединении |
| `QueryExecModeCacheDescribe` | хранит только типы, без подготовки на сервере |
| `QueryExecModeDescribeExec` | узнаёт типы каждый раз, две поездки |
| `QueryExecModeExec` | типы угадывает по Go, одна поездка |
| `QueryExecModeSimpleProtocol` | текстовый протокол |

PgBouncer с версии 1.21 поддерживает подготовленные запросы в режиме транзакций при `max_prepared_statements > 0`. Со старым выбирайте `QueryExecModeExec`.

## Общий и частный план

После пяти выполнений подготовленного запроса PostgreSQL может перейти на **общий план**, не зависящий от параметров. Если значения распределены неравномерно (один покупатель сделал половину заказов), общий план бывает плох: запрос быстр в консоли и медленен из программы. Проверка — `EXPLAIN (GENERIC_PLAN)`, лечение — `plan_cache_mode = force_custom_plan` для этого запроса.

## Быстрая загрузка

- Индексы и внешние ключи создают после загрузки новой таблицы.
- `CREATE UNLOGGED TABLE` не пишет журнал; после сбоя такая таблица пуста.
- После загрузки — `ANALYZE`.
- Порции по 10–50 тысяч строк: короткие транзакции и понятный повтор.
- `synchronous_commit = off` для сеанса: быстрее, но последние доли секунды могут пропасть при сбое сервера.

## Подвохи

- `Batch` без явной транзакции выполняется в неявной: ошибка отменяет все запросы пачки.
- У `SendBatch` обязателен `Close`: иначе соединение не вернётся.
- `CopyFrom` не применяет приведение типов SQL: значения Go должны подходить столбцам.
- `ON CONFLICT DO UPDATE` дважды для одного ключа в одной команде — ошибка `21000`: уберите повторы раньше.
- `count(*)` для номера страницы часто дороже самой страницы.
- `SELECT *` мешает `Index Only Scan`.

## Вопросы с собеседований

<details>
<summary>Почему вставка по одной медленная?</summary>


Сетевая поездка и `COMMIT` с записью на диск на каждую строку.


</details>

<details>
<summary>Чем `Batch` отличается от `COPY`?</summary>


Набор любых запросов против потока строк в одну таблицу.


</details>

<details>
<summary>Что такое N+1?</summary>


Запрос списка и ещё по запросу на каждый элемент.


</details>

<details>
<summary>Как его заметить?</summary>


Счётчик запросов в тесте, трассы, `pg_stat_statements`.


</details>

<details>
<summary>Чем плох `OFFSET`?</summary>


Читает все пропущенные строки и сдвигается при вставках.


</details>

<details>
<summary>Почему запрос быстр в psql и медленен из Go?</summary>


Другой план (общий), другие параметры, ожидание пула.


</details>

<details>
<summary>Как обновить миллион строк?</summary>


Порциями по ключу, отдельными транзакциями.


</details>

<details>
<summary>Как загрузить с заменой существующих?</summary>


`COPY` во временную таблицу, затем `INSERT … ON CONFLICT`.


</details>

<details>
<summary>Всегда ли `Seq Scan` плох?</summary>


Нет: для маленькой таблицы или большой доли строк он быстрее индекса.


</details>

<details>
<summary>Увеличит ли скорость большой пул?</summary>


До числа ядер и дисков базы; дальше запросы мешают друг другу.


</details>

## Чек-лист code review

- Нет запросов в цикле.
- Массовая вставка — `unnest` или `COPY`.
- Список ограничен и листается по ключу.
- Для нового запроса показан план.
- Долгое чтение не держит нужные другим соединения.

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Пул и context](../03-pool-and-context/overview.ru.md)
- [Планы запросов PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)

## Источники

- [pgx: QueryExecMode](https://pkg.go.dev/github.com/jackc/pgx/v5#QueryExecMode)
- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PgBouncer: max_prepared_statements](https://www.pgbouncer.org/config.html#max_prepared_statements)

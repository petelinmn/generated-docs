---
title: "MVCC и VACUUM: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# MVCC и VACUUM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [транзакции](../06-transactions/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Из модуля о транзакциях известно, что отчёт может читать заказы, пока их обновляют. Здесь — как это устроено и какой ценой. К концу модуля читатель объяснит, почему после обновления таблица стала вдвое больше, и что с этим делать.

## Подготовка

Контейнер PostgreSQL 17 и `psql` из [первого модуля](../01-postgresql-basics/basics.ru.md). Расширение `pageinspect` входит в поставку; для него нужен суперпользователь.

## Модель: правки без ластика

В бухгалтерской книге запись не стирают: зачёркивают и пишут новую. MVCC (multiversion concurrency control, управление параллельным доступом через версии) делает так же.

```mermaid
flowchart LR
  V1["version 1: new<br/>xmin=740, xmax=741"] -->|UPDATE by 741| V2["version 2: paid<br/>xmin=741, xmax=0"]
  V1 -.->|no one can see it| VAC["VACUUM frees the space"]
```

## Версии строки

```sql
CREATE TABLE orders (id int PRIMARY KEY, status text NOT NULL, total numeric NOT NULL)
  WITH (autovacuum_enabled = false);  -- only for the experiment
INSERT INTO orders VALUES (1,'new',500),(2,'new',700);
SELECT ctid, xmin, xmax, * FROM orders ORDER BY id;
UPDATE orders SET status='paid' WHERE id=1;
SELECT ctid, xmin, xmax, * FROM orders ORDER BY id;
```

```text
 ctid  | xmin | xmax | id | status | total
-------+------+------+----+--------+-------
 (0,1) |  740 |    0 |  1 | new    |   500
 (0,2) |  740 |    0 |  2 | new    |   700
 ctid  | xmin | xmax | id | status | total
-------+------+------+----+--------+-------
 (0,3) |  741 |    0 |  1 | paid   |   500
 (0,2) |  740 |    0 |  2 | new    |   700
```

`ctid` — адрес версии: страница и номер в ней. Заказ 1 «переехал» из `(0,1)` в `(0,3)`; номера транзакций на другом сервере будут другими. Старая версия физически на месте:

```sql
CREATE EXTENSION pageinspect;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('orders',0));
```

```text
 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |    740 |    741 | (0,3)
  2 |    740 |      0 | (0,2)
  3 |    741 |      0 | (0,3)
```

У строки 1 заполнен `t_xmax`, а `t_ctid` указывает на преемницу.

## Распухание и VACUUM

```sql
CREATE TABLE stock (id int PRIMARY KEY, qty int NOT NULL, note text NOT NULL)
  WITH (autovacuum_enabled = false);
INSERT INTO stock SELECT g, 0, repeat('x',50) FROM generate_series(1,100000) g;
VACUUM ANALYZE stock;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 9096 kB
UPDATE stock SET qty = qty + 1;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
VACUUM stock;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
UPDATE stock SET qty = qty + 1;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
```

Разбор:

1. `UPDATE` всех строк удвоил таблицу: старые и новые версии лежат рядом.
2. `VACUUM` не уменьшил файл — он пометил место свободным.
3. Второй `UPDATE` занял это место, и таблица не выросла.

Значит, «лишнее» место — не всегда проблема. Проблема — когда оно растёт без остановки.

## Когда что запускать

| Команда | Что делает | Блокирует чтение и запись |
|---|---|---|
| autovacuum | то же, что `VACUUM` и `ANALYZE`, в фоне | нет |
| `VACUUM t` | освобождает место внутри файла | нет |
| `VACUUM FULL t` | переписывает таблицу, возвращает место ОС | да, полностью |
| `ANALYZE t` | обновляет статистику для планировщика | нет |

`VACUUM FULL` в опыте вернул таблицу к 9096 kB, но на всё время работы держал исключительную блокировку и требовал места под копию.

## Попробуйте сами

<details>
<summary>Выполните <code>DELETE FROM stock</code> и посмотрите размер до и после <code>VACUUM</code>.</summary>

После `DELETE` размер не изменится. `VACUUM` может отрезать пустые страницы в конце файла — если пусты все, таблица сожмётся.

</details>

<details>
<summary>Включите autovacuum обратно и повторите <code>UPDATE</code>.</summary>

`ALTER TABLE stock RESET (autovacuum_enabled)`. Примерно в пределах минуты (`autovacuum_naptime`) появится значение в `last_autovacuum`.

</details>

## Ошибки новичка

- ❌ Выключить autovacuum, «чтобы не мешал» → мёртвые строки накапливаются.
- ❌ `VACUUM FULL` по расписанию.
- ❌ Ждать, что `DELETE` освободит диск.

## Итоги

- `UPDATE` и `DELETE` оставляют мёртвые версии.
- `VACUUM` делает их место пригодным для повторного использования.
- Autovacuum обычно справляется сам; за ним нужно следить, а не отключать.

**Дальше:** что мешает VACUUM и как настроить autovacuum — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Эксплуатация](../14-operations/basics.ru.md)

## Источники

- [MVCC](https://www.postgresql.org/docs/17/mvcc-intro.html)
- [Routine vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)

---
title: "Устройство баз данных"
lang: ru
track: databases-internals
kind: track
doc: overview
slug: databases-internals
tags: [databases-internals, storage-engine, btree, lsm-tree, mvcc, wal]
versions: "PostgreSQL 17.5"
default_level: 4
status: draft
updated: 2026-12-28
---

# Устройство баз данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек объясняет, как устроены базы данных изнутри: как данные лежат на диске, как работают индексы, как журнал предзаписи защищает от сбоев, как MVCC даёт согласованные снимки и как оптимизатор выбирает план. Это теоретическая основа для [PostgreSQL](../postgresql/overview.ru.md), [SQL Server](../mssql/overview.ru.md), [ClickHouse](../clickhouse/overview.ru.md) и [Redis](../redis/overview.ru.md): сравнивая их, видно, какие компромиссы выбрал каждый.

**Пререквизиты:** [SQL](../sql/overview.ru.md), [Операционные системы](../operating-systems/overview.ru.md), [Алгоритмы](../algorithms/overview.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Примеры | схемы, трассы по шагам и расчёты; SQL и SQLite там, где важно поведение настоящей СУБД. Исполняемый код — только в проекте модуля 15 (Python) |
| Наблюдение за реальной СУБД | PostgreSQL в контейнере (`pageinspect`, `EXPLAIN`) |
| Папка `code/` | на уровнях 1–4 не используется; всё внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Хранение и страницы](modules/01-storage-and-pages/overview.ru.md) — диск, страницы, heap-файлы, буферный пул
- [02 · B-деревья](modules/02-btree/overview.ru.md) — структура, вставка и разделение, B+-деревья
- [03 · LSM-деревья](modules/03-lsm/overview.ru.md) — memtable, SSTable, компакция, фильтры Блума
- [04 · WAL и восстановление](modules/04-wal-and-recovery/overview.ru.md) — журнал предзаписи, контрольные точки, ARIES
- [05 · Выполнение запросов](modules/05-query-execution/overview.ru.md) — парсер, оптимизатор, операторы, модель Volcano

### Часть 2. Продвинутые темы

- [06 · Транзакции и ACID](modules/06-transactions-and-acid/overview.ru.md) — атомарность, изоляция, долговечность, сериализуемость
- [07 · MVCC](modules/07-mvcc/overview.ru.md) — версии строк, снимки, vacuum, сравнение реализаций
- [08 · Блокировки и изоляция](modules/08-locking-and-isolation/overview.ru.md) — 2PL, предикатные блокировки, SSI, взаимные блокировки
- [09 · Соединения и оптимизатор](modules/09-joins-and-optimizer/overview.ru.md) — nested loop, hash, merge join, оценка кардинальности
- [10 · Колоночное хранение](modules/10-columnar-storage/overview.ru.md) — сжатие, векторизованное выполнение, сравнение со строчным

### Часть 3. Темы для опытных

- [11 · Репликация](modules/11-replication/overview.ru.md) — физическая и логическая, лаг, переключение
- [12 · Партиционирование и шардирование](modules/12-partitioning-and-sharding/overview.ru.md) — стратегии, ребалансировка, распределённые запросы
- [13 · Распределённые транзакции](modules/13-distributed-transactions/overview.ru.md) — 2PC, Spanner, Calvin
- [14 · Другие индексные структуры](modules/14-other-index-structures/overview.ru.md) — hash, GIN и GiST, R-деревья, bitmap, полнотекстовые
- [15 · Игрушечная база данных](modules/15-toy-database/overview.ru.md) — собственное key-value хранилище с WAL (проект)

## Связанные треки

- [SQL](../sql/overview.ru.md) — язык, который выполняет СУБД
- [PostgreSQL](../postgresql/overview.ru.md) — MVCC, WAL, планы
- [Microsoft SQL Server](../mssql/overview.ru.md) — блокировки и планы
- [ClickHouse](../clickhouse/overview.ru.md) — колоночное хранение
- [Redis](../redis/overview.ru.md) — хранилище в памяти
- [Kafka](../kafka/overview.ru.md) — журнал как структура данных
- [Распределённые системы](../distributed-systems/overview.ru.md) — репликация и консенсус
- [Операционные системы](../operating-systems/overview.ru.md) — файловые системы и память
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [MongoDB](../mongodb/overview.ru.md)

## Источники

- [PostgreSQL documentation: Concurrency Control (MVCC)](https://www.postgresql.org/docs/current/mvcc.html)
- [PostgreSQL documentation: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/current/wal.html)
- Alex Petrov. Database Internals (O'Reilly)

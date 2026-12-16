---
title: "MongoDB"
lang: ru
track: mongodb
kind: track
doc: overview
slug: mongodb
tags: [mongodb, nosql, document-database, aggregation, replication]
versions: ""
default_level: 4
status: draft
updated: 2026-12-15
---

# MongoDB

🌐 **Русский** · [English](overview.en.md)

## Коротко

MongoDB — документная база данных: записи хранятся как JSON-подобные документы (BSON) в коллекциях, схема гибкая, а связанные данные часто вкладываются друг в друга. Трек показывает, когда документная модель выигрывает у реляционной, как моделировать данные, строить индексы и конвейеры агрегации и как база масштабируется и обеспечивает согласованность.

**Пререквизиты:** [SQL](../sql/overview.ru.md) или [PostgreSQL](../postgresql/overview.ru.md) для сравнения; примеры на [Python](../python/overview.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Сервер | MongoDB в контейнере (replica set для транзакций и change streams) |
| Клиент | `mongosh`, драйвер `pymongo` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Документная модель](modules/01-document-model/overview.ru.md) — BSON, коллекции, сравнение с реляционной моделью
- [02 · CRUD](modules/02-crud/overview.ru.md) — `insert`, `find`, `update`, `delete`, операторы
- [03 · Запросы](modules/03-querying/overview.ru.md) — фильтры, проекции, сортировка, курсоры, пагинация
- [04 · Моделирование данных](modules/04-data-modeling/overview.ru.md) — встраивание или ссылки, паттерны, ограничения документа
- [05 · Индексы](modules/05-indexes/overview.ru.md) — одиночные, составные, multikey, TTL, partial, правило ESR

### Часть 2. Продвинутые темы

- [06 · Aggregation pipeline](modules/06-aggregation/overview.ru.md) — стадии, `$lookup`, `$group`, `$facet`
- [07 · Планы запросов](modules/07-query-plans/overview.ru.md) — `explain`, профилировщик, оптимизация
- [08 · Транзакции и согласованность](modules/08-transactions-and-consistency/overview.ru.md) — многодокументные транзакции, write и read concern
- [09 · Репликация](modules/09-replication/overview.ru.md) — replica set, выборы, oplog, read preference
- [10 · Валидация схемы и её эволюция](modules/10-schema-validation/overview.ru.md) — JSON Schema, версионирование документов
- [11 · Change streams](modules/11-change-streams/overview.ru.md) — события, resume token, CDC

### Часть 3. Темы для опытных

- [12 · Шардирование](modules/12-sharding/overview.ru.md) — ключ шардирования, чанки, балансировщик
- [13 · Движок хранения](modules/13-storage-engine/overview.ru.md) — WiredTiger: кэш, журнал, сжатие
- [14 · Безопасность и эксплуатация](modules/14-security-and-operations/overview.ru.md) — аутентификация, роли, шифрование, резервные копии
- [15 · Поиск и временные ряды](modules/15-search-and-time-series/overview.ru.md) — полнотекстовый и векторный поиск, time series collections
- [16 · MongoDB в приложениях](modules/16-mongodb-in-applications/overview.ru.md) — драйверы для C# и Python, паттерны, EF Core provider

## Связанные треки

- [SQL](../sql/overview.ru.md) — реляционная модель для сравнения
- [PostgreSQL](../postgresql/overview.ru.md) — JSONB и документы в реляционной БД
- [Redis](../redis/overview.ru.md) — другая NoSQL-модель
- [OpenSearch](../opensearch/overview.ru.md) — документы и поиск
- [Устройство баз данных](../databases-internals/overview.ru.md) — B-деревья, репликация, MVCC
- [Распределённые системы](../distributed-systems/overview.ru.md) — согласованность и консенсус
- [Kafka](../kafka/overview.ru.md) — CDC и потоки событий
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Aggregation Pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [PyMongo documentation](https://pymongo.readthedocs.io/en/stable/)

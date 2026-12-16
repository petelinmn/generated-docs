---
title: "ClickHouse"
lang: ru
track: clickhouse
kind: track
doc: overview
slug: clickhouse
tags: [clickhouse, olap, columnar-storage, mergetree, sql, analytics]
versions: "ClickHouse 26.8 LTS"
default_level: 4
status: draft
updated: 2026-12-08
---

# ClickHouse

🌐 **Русский** · [English](overview.en.md)

## Коротко

ClickHouse — колоночная СУБД с открытым кодом (Apache 2.0) для аналитики (OLAP): отчётов и агрегаций по миллиардам строк событий, логов и метрик. Значения каждой колонки лежат вместе и хорошо сжимаются, запрос читает только нужные колонки и выполняется параллельно блоками. Основное семейство движков — MergeTree: данные пишутся неизменяемыми частями, отсортированными по ключу, и сливаются в фоне. Работают с ClickHouse на SQL.

Это не замена транзакционной базе: первичный ключ не гарантирует уникальность, точечные изменения дороги, а многошаговые транзакции не являются обычным способом работы.

**Пререквизиты:** SQL — например, [трек PostgreSQL](../postgresql/overview.ru.md); Docker.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Сервер | `clickhouse:26.8` (LTS) в Docker, команда ниже |
| Консоль | `docker exec -it clickhouse clickhouse-client` |
| HTTP | `http://localhost:8123` |
| Код модулей | как в треке Python: `code/` с `pyproject.toml` (клиент `clickhouse-connect`), `examples/`, `solutions/`, `tests/` |
| Тесты модуля | `uv run pytest` внутри `code/`; тесты с живым сервером помечены `integration` и пропускаются без `localhost:8123` |
| Удалить сервер | `docker rm -f clickhouse` — вместе с данными |

```bash
docker run -d --name clickhouse -p 127.0.0.1:8123:8123 -p 127.0.0.1:9000:9000 \
  -e CLICKHOUSE_SKIP_USER_SETUP=1 --ulimit nofile=262144:262144 clickhouse:26.8
```

> `CLICKHOUSE_SKIP_USER_SETUP=1` оставляет пользователя `default` без пароля: **только** для локального одноразового опыта. Поэтому порты открыты лишь на `127.0.0.1`.

Примеры SQL в модулях выполняются в `clickhouse-client`; блоки одного документа идут по порядку и опираются на созданные раньше таблицы. Вывод под ними — настоящий, в формате `PrettyCompactMonoBlock`. Перед повторным прогоном удали таблицы или работай в новой базе:

```bash
docker exec -it clickhouse clickhouse-client -q "CREATE DATABASE learn"
docker exec -it clickhouse clickhouse-client --database learn
```

## Дорожная карта

Прогресс изучения отмечается в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы ClickHouse](modules/01-clickhouse-basics/overview.ru.md) — колоночное хранение, `clickhouse-client` и HTTP, таблицы, вставка, первые отчёты
- [02 · Типы данных и схема](modules/02-data-types-and-schema/overview.ru.md) — числа, строки, даты, `LowCardinality`, `Nullable`, `JSON`, кодеки сжатия
- [03 · MergeTree и первичный ключ](modules/03-mergetree-and-primary-key/overview.ru.md) — части и слияния, `ORDER BY`, разреженный индекс, партиции, `EXPLAIN`
- [04 · Запросы и агрегации](modules/04-queries-and-aggregations/overview.ru.md) — функции, `GROUP BY`, комбинаторы, окна, массивы, приближённые функции

### Часть 2. Продвинутые темы

- [05 · Загрузка данных](modules/05-inserting-data/overview.ru.md) — пакеты, асинхронные вставки, форматы, дедупликация, повторные попытки
- [06 · Материализованные представления и проекции](modules/06-materialized-views-and-projections/overview.ru.md) — инкрементальные представления, `AggregatingMergeTree`, проекции
- [07 · Соединения и словари](modules/07-joins-and-dictionaries/overview.ru.md) — алгоритмы `JOIN`, денормализация, словари
- [08 · Изменение данных и движки семейства MergeTree](modules/08-updates-deletes-and-engines/overview.ru.md) — мутации, лёгкие удаления и обновления, `ReplacingMergeTree`, `FINAL`
- [09 · Партиции, TTL и хранение](modules/09-partitioning-ttl-and-storage/overview.ru.md) — управление партициями, TTL, уровни хранения, объектное хранилище

### Часть 3. Темы для опытных

- [10 · Производительность запросов](modules/10-query-performance/overview.ru.md) — `system.query_log`, `EXPLAIN`, индексы пропуска, память
- [11 · Репликация и шардирование](modules/11-replication-and-sharding/overview.ru.md) — `ReplicatedMergeTree`, ClickHouse Keeper, `Distributed`
- [12 · Эксплуатация и безопасность](modules/12-operations-and-security/overview.ru.md) — пользователи, роли, квоты, резервные копии, мониторинг, обновления
- [13 · Интеграции](modules/13-integrations/overview.ru.md) — Kafka, PostgreSQL, S3, табличные функции

## Библиотеки и инструменты

- [clickhouse-connect](libraries/clickhouse-connect/overview.ru.md) — официальный клиент для Python
- [ClickHouse.Driver](libraries/clickhouse-driver-dotnet/overview.ru.md) — официальный клиент для .NET
- [clickhouse-client и clickhouse-local](tools/clickhouse-client/overview.ru.md) — консоль и запросы к файлам без сервера

## Рецепты

- [Аналитика логов](recipes/log-analytics/overview.ru.md) — схема, TTL, агрегаты по времени
- [Продуктовая аналитика](recipes/product-analytics/overview.ru.md) — события, воронки, удержание

## Проекты

- [Сервис аналитики](projects/analytics-service/overview.ru.md) — приём событий и отчёты по ним

## Связанные треки

- [PostgreSQL](../postgresql/overview.ru.md) — транзакционная база и частый источник данных
- [Kafka](../kafka/overview.ru.md) — поток событий на входе
- [OpenSearch](../opensearch/overview.ru.md) — когда нужен полнотекстовый поиск, а не только агрегации
- [Python](../python/overview.ru.md) — язык клиента в примерах
- [Docker](../docker/overview.ru.md) — запуск сервера
- [Устройство баз данных](../databases-internals/overview.ru.md) — страницы, WAL, MVCC, репликация, шардирование изнутри
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)

## Источники

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Docker Official Image](https://hub.docker.com/_/clickhouse)

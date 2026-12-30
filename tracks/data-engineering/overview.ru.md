---
title: "Data engineering"
lang: ru
track: data-engineering
kind: track
doc: overview
slug: data-engineering
tags: [data-engineering, etl, data-warehouse, stream-processing]
versions: "Python 3.13; DuckDB 2.0"
default_level: 4
status: draft
updated: 2026-12-30
---

# Data engineering

🌐 **Русский** · [English](overview.en.md)

## Коротко

Data engineering — доставка данных из источников туда, где по ним строят отчёты и модели: вовремя, без потерь и дублей. Трек связывает базы данных, очереди и аналитические хранилища в конвейеры и показывает, как их проверять и чинить.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — данные интернет-магазина «Лавка чая»: заказы, платежи и расходы на рекламу. Примеры запускаются локально на Python с DuckDB, без серверов. Незнакомые понятия объясняет [словарь трека](glossary.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Язык и среда | Python и SQL |
| Инструменты | DuckDB и PostgreSQL; Apache Airflow, Apache Spark и dbt в своих модулях; серверы в Docker |
| Тесты | pytest (с уровня 6) |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Конвейеры данных](modules/01-data-pipelines/overview.ru.md) — источники и приёмники, batch и stream, ETL и ELT
- [02 · Форматы файлов](modules/02-file-formats/overview.ru.md) — CSV, JSON, Avro, Parquet, сжатие, схемы
- [03 · Моделирование хранилища](modules/03-data-warehouse-modeling/overview.ru.md) — OLTP и OLAP, факты и измерения, SCD
- [04 · Стратегии загрузки](modules/04-loading-strategies/overview.ru.md) — инкрементальная загрузка, CDC, идемпотентность, backfill

### Часть 2. Продвинутые темы

- [05 · Оркестрация](modules/05-orchestration/overview.ru.md) — Airflow: DAG, расписания, повторы, зависимости
- [06 · Преобразования в dbt](modules/06-transformations-with-dbt/overview.ru.md) — модели, тесты, документация, lineage
- [07 · Распределённая обработка](modules/07-distributed-processing/overview.ru.md) — Spark: партиции, shuffle, перекос данных
- [08 · Потоковая обработка](modules/08-stream-processing/overview.ru.md) — окна, водяные знаки, состояние, гарантии доставки

### Часть 3. Темы для опытных

- [09 · Data lake и lakehouse](modules/09-data-lake-and-lakehouse/overview.ru.md) — объектное хранилище, Iceberg и Delta, компакция
- [10 · Качество данных](modules/10-data-quality/overview.ru.md) — проверки, контракты, наблюдаемость конвейеров
- [11 · Управление данными и стоимость](modules/11-governance-and-cost/overview.ru.md) — каталог, доступ, персональные данные, расходы

## Связанные треки

- [Kafka](../kafka/overview.ru.md) — потоки событий
- [ClickHouse](../clickhouse/overview.ru.md) — колоночное хранилище
- [SQL](../sql/overview.ru.md) — язык запросов
- [PostgreSQL](../postgresql/overview.ru.md) — источник данных

## Источники

- [Apache Airflow documentation](https://airflow.apache.org/docs/)
- [Apache Spark documentation](https://spark.apache.org/docs/latest/)
- [dbt documentation](https://docs.getdbt.com/docs/introduction)

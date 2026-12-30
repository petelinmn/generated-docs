---
title: "Репликация"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 11-replication
part: 3
levels: [1, 2, 3, 4]
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Репликация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Репликация держит копию данных PostgreSQL на других серверах, передавая журнал WAL. Физическая копирует весь кластер, логическая — выбранные таблицы.

## Ключевые идеи

- WAL записывается раньше данных, и его можно воспроизвести где угодно.
- Standby физической репликации только читает.
- По умолчанию репликация асинхронная; синхронная ждёт подтверждения и может остановить запись.
- Слот удерживает WAL и может заполнить диск.
- Логическая репликация не переносит DDL и последовательности.
- Автоматического failover в ядре нет.
- Реплика не заменяет резервную копию.

## Минимальный пример

На primary:

```sql
SELECT application_name, state, sync_state FROM pg_stat_replication;
```

## Когда применять, а когда нет

- ✅ Горячий резерв, разгрузка чтения, переезд между версиями с малым простоем.
- ❌ Как замена бэкапам.
- ❌ Для масштабирования записи: все записи идут на один primary.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | WAL, стенд, первый standby |
| [2. Продвинутая теория](advanced.ru.md) | отставание, синхронность, слоты, логическая репликация, переключение |
| [3. Экспертная теория](expert.ru.md) | справочник, конфликты, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql 11-replication level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql 11-replication level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [01 · Основы](../01-postgresql-basics/overview.ru.md), [06 · Транзакции](../06-transactions/overview.ru.md)
- Дальше: следующий модуль [дорожной карты PostgreSQL](../../overview.ru.md)
- То же в других треках: [system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md), [Kafka](../../../kafka/modules/07-replication-and-availability/overview.ru.md), [RabbitMQ](../../../rabbitmq/modules/08-clustering/overview.ru.md)
- [Резервные копии PostgreSQL](../12-backups-and-recovery/overview.ru.md)
- [MSSQL: высокая доступность](../../../mssql/modules/11-high-availability/overview.ru.md)
- Репликация и шардирование в ClickHouse: [Репликация и шардирование](../../../clickhouse/modules/11-replication-and-sharding/overview.ru.md)
- [Oracle: Data Guard](../../../oracle/modules/12-data-guard/overview.ru.md)

---
title: "06 · Базы данных"
lang: ru
track: cloud
kind: module
doc: overview
slug: 06-databases
part: 2
levels: [1, 2, 3, 4]
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-04
---

# 06 · Базы данных

🌐 **Русский** · [English](overview.en.md)

> Управляемая база в Azure снимает с вас установку, патчи и резервные копии, но не проектирование схемы, ключей и запросов.

## Коротко

Три главных варианта: Azure SQL Database, Azure Database for PostgreSQL и Cosmos DB. Настоящие сервисы здесь не запускались: поведение описано по документации, а код — модели, показывающие эффект распределения ключей и повторов.

## Ключевые идеи

- Реляционная база — выбор по умолчанию, NoSQL — под известные паттерны доступа.
- В Cosmos DB ключ партиции определяет масштабируемость и не меняется на месте.
- Всё в Cosmos DB стоит request units.
- Временные ошибки в облаке нормальны: повторяйте с задержкой.
- Резервная копия не проверена, пока вы из неё не восстановились.

## Минимальный пример

```console
$ az sql db create -g learn --server learn-sql -n shop --compute-model Serverless --edition GeneralPurpose
$ az cosmosdb sql container create -g learn -a learn-cosmos -d shop -n orders --partition-key-path /customerId
```

## Когда использовать и когда нет

| Нужно | Сервис |
|---|---|
| Транзакции, связи, T-SQL | Azure SQL Database |
| Экосистема PostgreSQL | Azure Database for PostgreSQL |
| Глобальное распределение, чтение по ключу с малой задержкой | Cosmos DB |
| Кэш | Azure Managed Redis |
| Полный контроль над СУБД | база на виртуальной машине |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выбор сервиса, Azure SQL, PostgreSQL, Cosmos DB |
| [2. Продвинутая теория](advanced.ru.md) | ключ партиции, request units, согласованность, временные ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 06-databases level 5` |
| 6. Тесты | пока не создан — `/learn cloud 06-databases level 6` |

## Связанные материалы

- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Репликация и партиционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Согласованность](../../../system-design/modules/07-consistency-and-cap/overview.ru.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.ru.md)
- [Облака: обмен сообщениями](../07-messaging/overview.ru.md)

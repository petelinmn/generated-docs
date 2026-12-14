---
title: "06 · Базы данных: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# 06 · Базы данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Что выбрать и что даёт платформа.

## Реляционные сервисы

| Сервис | Что это |
|---|---|
| Azure SQL Database | управляемая база на движке SQL Server |
| Azure SQL Managed Instance | почти полный экземпляр SQL Server для переноса |
| Azure Database for PostgreSQL (flexible server) | управляемый PostgreSQL |

В модели vCore у Azure SQL есть уровни General Purpose (сбалансированный), Business Critical (низкая задержка ввода-вывода) и Hyperscale (большие объёмы и быстрое масштабирование); есть и более старая модель DTU. PostgreSQL flexible server умеет держать тёплый резервный сервер в другой зоне с синхронной репликацией.

## Cosmos DB

Cosmos DB for NoSQL хранит JSON-документы в контейнерах. Иерархия: account → database → container → item. У каждого элемента есть `id` и значение ключа партиции; вместе они дают самое дешёвое обращение — точечное чтение (point read). Размер элемента — до 2 МБ.

## Что делает платформа с копиями

Azure SQL Database сама делает полные (еженедельно), разностные (каждые 12 или 24 часа) и журнальные (примерно каждые 10 минут) копии. Восстановление на момент времени по умолчанию покрывает 7 дней (настраивается от 1 до 35); долгосрочное хранение — до 10 лет. Восстановление создаёт **новую** базу: приложение придётся переключить на неё, и это стоит отрепетировать.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Репликация и партиционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Согласованность](../../../system-design/modules/07-consistency-and-cap/overview.ru.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.ru.md)

## Источники

- [Cosmos DB consistency levels](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
- [Request units](https://learn.microsoft.com/en-us/azure/cosmos-db/request-units)
- [Partitioning](https://learn.microsoft.com/en-us/azure/cosmos-db/partitioning-overview)
- [Cosmos DB limits](https://learn.microsoft.com/en-us/azure/cosmos-db/concepts-limits)
- [vCore service tiers](https://learn.microsoft.com/en-us/azure/azure-sql/database/service-tiers-sql-database-vcore)
- [Serverless compute](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-overview)
- [Common connection errors](https://learn.microsoft.com/en-us/azure/azure-sql/database/troubleshoot-common-errors-issues)
- [Automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [PostgreSQL flexible server](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/overview)

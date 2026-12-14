---
title: "17 · Мультиоблако и миграция: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 17 · Мультиоблако и миграция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Как облака соотносятся друг с другом и какие есть пути миграции.

## Соответствия сервисов

| Задача | Azure | AWS | Google Cloud |
|---|---|---|---|
| Виртуальные машины | Virtual Machines | EC2 | Compute Engine |
| Объектное хранилище | Blob Storage | S3 | Cloud Storage |
| Функции | Functions | Lambda | Cloud Functions |
| Kubernetes | AKS | EKS | GKE |
| Очереди и топики | Service Bus, Queue Storage, Event Grid | SQS, SNS | Pub/Sub |
| NoSQL | Cosmos DB, Table Storage | DynamoDB | Firestore, Bigtable |
| Идентичность и доступ | Entra ID, Azure RBAC | IAM | IAM |

Это отправные точки, а не замены один в один: различаются модели прав, согласованности, ограничения, цены и поведение при отказах. Даже совместимый API не гарантирует совпадения возможностей.

> ⚠️ Проверить: 

## Стратегии миграции

Сначала для каждого приложения решают: **retire** (выключить), **retain** (оставить), **replace** (взять готовое) или **migrate**. Для переезжающих Cloud Adoption Framework называет пять стратегий:

| Стратегия | Что меняется |
|---|---|
| Rehost | только место: серверы становятся виртуальными машинами |
| Replatform | платформа с небольшими правками, например ВМ → App Service |
| Refactor | код, архитектура прежняя |
| Rearchitect | архитектура и код |
| Rebuild | новое cloud-native решение вместо старого |

## Инструменты

- **Azure Catalyst** — новое (с ноября 2026) название Azure Migrate: обнаружение, оценка готовности и стоимости, перенос серверов, баз и веб-приложений. Документация и часть интерфейсов могут ещё называть его по-старому.
- **Azure Database Migration Service** — перенос баз в Azure SQL; режим online сокращает простой.
- **AzCopy** копирует в Azure Storage, в том числе из Amazon S3 и (в preview) из Google Cloud Storage; для объёмов больше 1 ТБ Microsoft советует Azure Storage Mover.
- **Data Box** — физическая доставка больших объёмов.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [09 · Контейнеры](../../modules/09-containers/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Стратегии деплоя](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Select a migration strategy](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/plan/select-cloud-migration-strategy)
- [Azure Catalyst](https://azure.microsoft.com/en-us/products/catalyst)
- [Azure Migrate documentation](https://learn.microsoft.com/en-us/azure/migrate/migrate-services-overview)
- [Database Migration Service](https://learn.microsoft.com/en-us/azure/dms/dms-overview)
- [AWS to Azure](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)
- [AzCopy](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azcopy-v10)

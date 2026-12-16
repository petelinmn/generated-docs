---
title: "Облака"
lang: ru
track: cloud
kind: track
doc: overview
slug: cloud
tags: [cloud, azure, aws, gcp, infrastructure]
versions: "Microsoft Azure; Azure CLI 2.90.0; Azurite 3.38.0; .NET 11"
default_level: 4
status: draft
updated: 2026-12-07
---

# Облака

🌐 **Русский** · [English](overview.en.md)

## Коротко

Облачная платформа даёт вычисления, хранение, сеть и готовые сервисы по требованию через API, а платите вы за потреблённое. Трек строится вокруг Microsoft Azure; AWS и Google Cloud появляются в таблицах соответствий, чтобы знания переносились между провайдерами. Приложения в примерах — на C#/.NET.

**Пререквизиты:** базовые сети, командная строка Linux и один язык программирования; полезны треки [Docker](../docker/overview.ru.md) и [C#](../csharp/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Управление ресурсами | Azure CLI (`az`); для настоящих команд нужна подписка Azure |
| Инфраструктура как код | Bicep (`az bicep`) |
| Локальная эмуляция хранилища | Azurite: `npm install azurite`, запуск `npx azurite` |
| SDK | .NET 11 и пакеты `Azure.*` |
| Код модуля | уровни 1–4 без `code/`: примеры внутри документов |
| Тесты уровня 6 | xUnit v3, `dotnet test`; тесты с эмулятором пропускаются, если он не запущен |

> Материалы трека проверялись без подписки Azure. Всё, что можно выполнить локально (SDK поверх эмуляторов, справка CLI, расчёты), запущено; поведение самих облачных сервисов описано по официальной документации и помечено `⚠️ Проверить`.

> Облачные ресурсы стоят денег, пока существуют. Для опытов используйте отдельную группу ресурсов, удаляйте её после работы и настройте бюджет с уведомлениями.

## Дорожная карта

Прогресс изучения ведётся в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы облаков и Azure](modules/01-cloud-fundamentals/overview.ru.md) — модели услуг, разделение ответственности, регионы и зоны, иерархия ресурсов, Resource Manager
- [02 · Идентичность и доступ](modules/02-identity-and-access/overview.ru.md) — Microsoft Entra ID, субъекты, managed identity, RBAC, `DefaultAzureCredential`
- [03 · Вычисления](modules/03-compute/overview.ru.md) — виртуальные машины, scale sets, App Service, Container Apps, Functions: как выбрать
- [04 · Хранилище](modules/04-storage/overview.ru.md) — Blob, Queue, Table, Files, диски, избыточность, уровни доступа, SAS
- [05 · Сети](modules/05-networking/overview.ru.md) — VNet, подсети, NSG, private endpoint, балансировщики, DNS

### Часть 2. Продвинутые темы

- [06 · Базы данных](modules/06-databases/overview.ru.md) — Azure SQL, PostgreSQL, Cosmos DB, партиционирование и согласованность
- [07 · Обмен сообщениями](modules/07-messaging/overview.ru.md) — Service Bus, Event Grid, Event Hubs, Storage Queues
- [08 · Serverless](modules/08-serverless/overview.ru.md) — Azure Functions, триггеры и привязки, планы, Durable Functions
- [09 · Контейнеры](modules/09-containers/overview.ru.md) — Container Registry, Container Apps, AKS
- [10 · Инфраструктура как код](modules/10-infrastructure-as-code/overview.ru.md) — ARM, Bicep, модули, what-if, сравнение с Terraform
- [11 · Секреты и конфигурация](modules/11-secrets-and-configuration/overview.ru.md) — Key Vault, App Configuration, ротация
- [12 · Наблюдаемость](modules/12-observability/overview.ru.md) — Azure Monitor, Application Insights, KQL, OpenTelemetry

### Часть 3. Темы для опытных

- [13 · Надёжность и аварийное восстановление](modules/13-reliability-and-disaster-recovery/overview.ru.md) — SLA, зоны и регионы, RPO и RTO, резервное копирование
- [14 · Безопасность](modules/14-security/overview.ru.md) — эшелонированная защита, сетевая изоляция, шифрование, Defender for Cloud
- [15 · Стоимость](modules/15-cost-management/overview.ru.md) — модели оплаты, резервы и spot, бюджеты, FinOps
- [16 · Управление и стандарты](modules/16-governance/overview.ru.md) — management groups, Azure Policy, теги, landing zones
- [17 · Мультиоблако и миграция](modules/17-multicloud-and-migration/overview.ru.md) — соответствия AWS и GCP, переносимость, стратегии миграции

## Связанные треки

- [System Design](../system-design/overview.ru.md) — принципы, которые облачные сервисы реализуют
- [Docker](../docker/overview.ru.md) и [Kubernetes](../kubernetes/overview.ru.md) — контейнеры и оркестрация
- [CI/CD](../cicd/overview.ru.md) — доставка изменений в облако
- [C#](../csharp/overview.ru.md) — язык примеров
- [Идентификация · Провайдеры идентификации](../identity/modules/08-identity-providers/overview.ru.md)
- [Безопасность инфраструктуры: безопасность облака](../infrastructure-security/modules/07-cloud-security/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)

## Источники

- [Azure fundamentals documentation](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/azure-setup-guide/organize-resources)
- [Azure Architecture Center](https://learn.microsoft.com/en-us/azure/architecture/guide/)
- [AWS to Azure services comparison](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)

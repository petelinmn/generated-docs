---
title: "01 · Основы облаков и Azure: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 01 · Основы облаков и Azure: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Модели услуг, иерархия ресурсов и первые инструменты.

## Модели услуг и ответственность

| Модель | Вы управляете | Провайдер управляет | Пример в Azure |
|---|---|---|---|
| IaaS | ОС, runtime, приложение, настройки сети | железо, гипервизор, датацентры | Virtual Machines |
| PaaS | приложение и его настройки | ОС, runtime, масштабирование платформы | App Service, Azure SQL Database |
| SaaS | настройки и пользователей | всё приложение | Microsoft 365 |

Это модель разделения ответственности (shared responsibility). При любой модели за вами остаются данные, конечные устройства, учётные записи и управление доступом. Утечка из-за открытого наружу хранилища — ваша ошибка, а не провайдера.

## Иерархия ресурсов

| Уровень | Назначение |
|---|---|
| Management group | объединяет подписки; на неё назначают политики и права. Дерево — до шести уровней без учёта корня и подписок |
| Subscription | граница оплаты и квот |
| Resource group | ресурсы с общим жизненным циклом |
| Resource | сам сервис: машина, учётная запись хранения, база |

Каждый ресурс лежит ровно в одной группе, а удаление группы удаляет всё содержимое. Регион группы задаёт, где хранятся её метаданные; ресурсы внутри могут быть в других регионах. У каждого ресурса есть идентификатор, отражающий иерархию:

```csharp
var id = new ResourceIdentifier(
    "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/shop-prod" +
    "/providers/Microsoft.Sql/servers/shop/databases/orders");
Console.WriteLine($"subscription: {id.SubscriptionId}");
Console.WriteLine($"group:        {id.ResourceGroupName}");
Console.WriteLine($"type:         {id.ResourceType}");
Console.WriteLine($"name:         {id.Name}");
Console.WriteLine($"parent:       {id.Parent!.Name} ({id.Parent.ResourceType})");
```

```text
subscription: 00000000-0000-0000-0000-000000000000
group:        shop-prod
type:         Microsoft.Sql/servers/databases
name:         orders
parent:       shop (Microsoft.Sql/servers)
```

## Регионы и зоны доступности

- **Регион** — географическая площадка с датацентрами. От него зависят задержка, цены, набор сервисов и место хранения данных.
- **Зона доступности** — логическая группа из одного или нескольких физически раздельных датацентров внутри региона.
- **Zonal**-ресурс живёт в одной выбранной вами зоне и сам по себе от её отказа не защищён. **Zone-redundant**-ресурс сервис сам распределяет по зонам.
- Некоторые регионы объединены в пары (region pairs), но не все. Пара не реплицирует ваши данные сама по себе: это делают только отдельные функции сервисов, например geo-redundant storage.

## Инструменты

Управлять можно через портал, Azure CLI, Azure PowerShell, SDK и шаблоны (Bicep, ARM). Команды без входа в подписку:

```console
$ az cloud list --query [].name -o tsv
AzureCloud
AzureChinaCloud
AzureUSGovernment
AzureGermanCloud
AzureBleuCloud

$ az cloud show --query endpoints.resourceManager -o tsv
https://management.azure.com/

$ az group list
ERROR: Please run 'az login' to setup account.
```

Поддерживается несколько изолированных облаков, у каждого свои адреса. Для работы с подпиской сначала выполняется `az login`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Azure Resource Manager overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/overview)
- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Control plane and data plane](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/control-plane-and-data-plane)
- [Lock resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tag resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Deployment modes](https://learn.microsoft.com/en-us/azure/azure-resource-manager/templates/deployment-modes)
- [Shared responsibility](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [Availability zones](https://learn.microsoft.com/en-us/azure/reliability/availability-zones-overview)
- [Region pairs](https://learn.microsoft.com/en-us/azure/reliability/regions-paired)
- [AWS to Azure comparison](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure comparison](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)

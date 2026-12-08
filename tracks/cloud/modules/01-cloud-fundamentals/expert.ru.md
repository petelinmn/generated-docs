---
title: "01 · Основы облаков и Azure: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 01 · Основы облаков и Azure: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Ограничение частоты и повторы

API управления ограничивает частоту запросов и отвечает `429` с заголовком `Retry-After`. SDK повторяет запрос сам:

```csharp
const string subscriptionId = "11111111-1111-1111-1111-111111111111";
var attempts = 0;
var fake = new FakeAzure((request, n) =>
{
    attempts = n;
    var busy = FakeAzure.Json("""{"error":{"code":"TooManyRequests","message":"slow down"}}""",
        System.Net.HttpStatusCode.TooManyRequests);
    busy.Headers.Add("Retry-After", "1");
    return busy;
});
var options = new ArmClientOptions { Transport = new HttpClientTransport(fake) };
Console.WriteLine($"MaxRetries by default: {options.Retry.MaxRetries}");
var arm = new ArmClient(new FakeCredential(), subscriptionId, options);
try
{
    await arm.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId))
        .GetResourceGroups().GetAsync("demo");
}
catch (RequestFailedException e)
{
    Console.WriteLine($"status {e.Status}, code {e.ErrorCode}, attempts {attempts}");
}
```

```text
MaxRetries by default: 3
token requested for scope https://management.azure.com//.default
status 429, code TooManyRequests, attempts 4
```

Одна попытка плюс повторы по умолчанию — и только потом исключение. Свой цикл повторов поверх этого умножает число запросов и усугубляет перегрузку.

## Соответствия AWS и Google Cloud

| Azure | AWS | Google Cloud |
|---|---|---|
| Subscription | Account | ближе всего project |
| Management group | Organizations OU | ближе всего folder |
| Resource group | AWS Resource Groups (другая семантика) | прямого аналога нет |
| Resource Manager и Bicep | CloudFormation, CDK | Deployment Manager |
| Microsoft Entra ID | IAM Identity Center, IAM | Cloud Identity |
| Azure Policy | AWS Config (и service control policies как ограждения) | Organization Policy Service |

Главное отличие: группа ресурсов в Azure — это контейнер с жизненным циклом, удаление которого удаляет ресурсы; группы в AWS — это выборки по тегам или стекам.

> ⚠️ Проверить: 

## Как организовать подписки и группы

- Разделяйте production и остальное хотя бы подписками: у них разные права, квоты и бюджеты.
- Группа ресурсов — по жизненному циклу: то, что создаётся и удаляется вместе.
- Теги вроде `owner`, `env`, `cost-center` задавайте при создании и проверяйте политикой.
- Квоты действуют на подписку и регион: проверяйте их до запуска, а не во время аварии.
- Перемещение ресурса между группами возможно не для всех типов: проектируйте заранее.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что остаётся на вас даже в SaaS?</summary>

Данные, учётные записи, устройства и управление доступом.

→ [основы](basics.ru.md#модели-услуг-и-ответственность)

</details>

<details><summary>2. Что произойдёт при удалении группы ресурсов?</summary>

Удалятся все ресурсы в ней.

→ [основы](basics.ru.md#иерархия-ресурсов)

</details>

<details><summary>3. Может ли ресурс быть в другом регионе, чем его группа?</summary>

Да.

→ [основы](basics.ru.md#иерархия-ресурсов)

</details>

<details><summary>4. Чем zonal отличается от zone-redundant?</summary>

Первый в одной зоне, второй распределён сервисом по зонам.

→ [основы](basics.ru.md#регионы-и-зоны-доступности)

</details>

<details><summary>5. Реплицирует ли region pair ваши данные?</summary>

Нет, только отдельные функции сервисов.

→ [основы](basics.ru.md#регионы-и-зоны-доступности)

</details>

<details><summary>6. Почему повторное создание не плодит ресурсы?</summary>

Это `PUT` по идентификатору с описанием состояния.

→ [продвинутая](advanced.ru.md#resource-manager-это-rest-api)

</details>

<details><summary>7. Запрещает ли `ReadOnly` писать блобы?</summary>

Нет, это плоскость данных.

→ [продвинутая](advanced.ru.md#плоскость-управления-и-плоскость-данных)

</details>

<details><summary>8. Наследуются ли теги от группы?</summary>

Нет.

→ [продвинутая](advanced.ru.md#блокировки-и-теги)

</details>

<details><summary>9. Чем опасен complete mode?</summary>

Удаляет всё, чего нет в шаблоне.

→ [продвинутая](advanced.ru.md#режимы-развёртывания-шаблонов)

</details>

<details><summary>10. Что делать с `429`?</summary>

Полагаться на повторы SDK и `Retry-After`, снижать частоту.

→ [эксперт](expert.ru.md#ограничение-частоты-и-повторы)

</details>

<details><summary>11. Аналог подписки в AWS?</summary>

Account.

→ [эксперт](expert.ru.md#соответствия-aws-и-google-cloud)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

---
title: "10 · Инфраструктура как код: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 10 · Инфраструктура как код: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Deployment stacks

Incremental-развёртывание не удаляет то, что вы убрали из файла. **Deployment stack** запоминает управляемые ресурсы и решает, что делать с выпавшими:

| `actionOnUnmanage` | Что происходит с выпавшими |
|---|---|
| `detachAll` (по умолчанию) | перестают управляться, но остаются |
| `deleteResources` | удаляются ресурсы, группы остаются |
| `deleteAll` | удаляются ресурсы и группы |

**Deny settings** (`none`, `denyDelete`, `denyWriteAndDelete`) запрещают менять управляемые ресурсы в обход стека; действуют только в плоскости управления. `deleteAll` с группами ресурсов удаляет всё их содержимое — применяйте осознанно.

> ⚠️ Проверить: 

## Bicep и Terraform

| | Bicep | Terraform |
|---|---|---|
| Охват | Azure | множество провайдеров |
| Состояние | не хранится: источник истины — сам Azure | файл state, который надо защищать и копировать |
| Предпросмотр | what-if | `terraform plan` |
| Ручные изменения | отразите в шаблоне | импортируйте и обновите код |
| Удаление выпавшего | deployment stacks | `plan` предлагает удалить |

Файл state может содержать секреты: храните его в защищённом удалённом хранилище с блокировкой.

> ⚠️ Проверить: 

## Практика и соответствия

- Конвейер: линтер → what-if в pull request → развёртывание после одобрения.
- Конвейер получает доступ через [workload identity federation](../02-identity-and-access/expert.ru.md), а не секрет.
- Разные параметры на среду, один шаблон.
- Изменения «только через код»: закрепите правами.

| Azure | AWS | Google Cloud |
|---|---|---|
| Bicep, ARM templates | CloudFormation, CDK | Deployment Manager |
| Deployment stacks | CloudFormation stacks | — |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что даёт IaC?</summary>

Воспроизводимость, ревью, восстановление.

→ [основы](basics.ru.md#зачем-iac)

</details>

<details><summary>2. Во что компилируется Bicep?</summary>

В ARM-шаблон JSON.

→ [основы](basics.ru.md#первый-файл-bicep)

</details>

<details><summary>3. Что делает `existing`?</summary>

Ссылается на ресурс, не развёртывая.

→ [основы](basics.ru.md#модули-и-существующие-ресурсы)

</details>

<details><summary>4. Нужен ли `dependsOn` при ссылке по имени?</summary>

Нет.

→ [продвинутая](advanced.ru.md#зависимости-и-параллельность)

</details>

<details><summary>5. Что показывает `Ignore`?</summary>

Ресурс есть в Azure, но не в файле.

→ [продвинутая](advanced.ru.md#what-if)

</details>

<details><summary>6. Гарантирует ли what-if результат?</summary>

Нет.

→ [продвинутая](advanced.ru.md#what-if)

</details>

<details><summary>7. Защищает ли `@secure()` производные значения?</summary>

Нет.

→ [продвинутая](advanced.ru.md#секреты-в-параметрах)

</details>

<details><summary>8. Что делает `detachAll`?</summary>

Перестаёт управлять, не удаляя.

→ [эксперт](expert.ru.md#deployment-stacks)

</details>

<details><summary>9. Где состояние у Bicep?</summary>

В самом Azure, отдельного файла нет.

→ [эксперт](expert.ru.md#bicep-и-terraform)

</details>

<details><summary>10. Чем рискован state Terraform?</summary>

В нём могут быть секреты, и его потеря болезненна.

→ [эксперт](expert.ru.md#bicep-и-terraform)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [GitOps](../../../cicd/modules/13-gitops/overview.ru.md)
- [Helm в Kubernetes](../../../kubernetes/modules/13-helm/overview.ru.md)

## Источники

- [Bicep overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/overview)
- [Bicep file structure](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/file)
- [Parameters](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/parameters)
- [Modules](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/modules)
- [Existing resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/existing-resource)
- [What-if](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deploy-what-if)
- [Deployment stacks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deployment-stacks)
- [Terraform and Bicep](https://learn.microsoft.com/en-us/azure/developer/terraform/comparing-terraform-and-bicep)

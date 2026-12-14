---
title: "10 · Инфраструктура как код: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 10 · Инфраструктура как код: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Язык и структура файла.

## Зачем IaC

- Воспроизводимость: тестовая и боевая среды из одного описания.
- Ревью и история: изменения инфраструктуры видны в pull request.
- Восстановление: среду можно создать заново.
- Меньше «снежинок», настроенных руками.

Bicep компилируется в ARM-шаблон (JSON) и применяется через [Resource Manager](../01-cloud-fundamentals/advanced.ru.md).

## Первый файл Bicep

Пример из документации:

```bicep
@minLength(3)
@maxLength(11)
param storagePrefix string

@allowed([
  'Standard_LRS'
  'Standard_GRS'
  'Standard_RAGRS'
  'Standard_ZRS'
  'Premium_LRS'
  'Premium_ZRS'
  'Standard_GZRS'
  'Standard_RAGZRS'
])
param storageSKU string = 'Standard_LRS'

param location string

var uniqueStorageName = '${storagePrefix}${uniqueString(resourceGroup().id)}'

resource stg 'Microsoft.Storage/storageAccounts@2025-06-01' = {
  name: uniqueStorageName
  location: location
  sku: {
    name: storageSKU
  }
  kind: 'StorageV2'
  properties: {
    supportsHttpsTrafficOnly: true
  }
}

output storageEndpoint object = stg.properties.primaryEndpoints
```

- `param` — вход, `var` — вычисление, `resource` — ресурс с типом и версией API, `output` — результат.
- Декораторы проверяют значения: `@allowed`, `@minLength`, `@maxLength`, `@minValue`, `@maxValue`.
- `uniqueString(resourceGroup().id)` даёт стабильный суффикс: имя учётной записи хранения должно быть уникально.

> ⚠️ Проверить: 

## Модули и существующие ресурсы

```bicep
module stgModule '../storageAccount.bicep' = {
  name: 'storageDeploy'
  params: {
    storagePrefix: 'examplestg1'
  }
}

output storageEndpoint object = stgModule.outputs.storageEndpoint
```

```bicep
resource stg 'Microsoft.Storage/storageAccounts@2025-06-01' existing = {
  name: 'examplestorage'
}

output blobEndpoint string = stg.properties.primaryEndpoints.blob
```

Модуль — это переиспользуемый файл со своими параметрами и выходами. `existing` ссылается на уже созданный ресурс, не развёртывая его; если его нет, развёртывание падает.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

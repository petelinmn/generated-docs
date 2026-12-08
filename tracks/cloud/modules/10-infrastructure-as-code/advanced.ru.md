---
title: "10 · Инфраструктура как код: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 10 · Инфраструктура как код: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Зависимости и параллельность

Если один ресурс использует символическое имя другого, зависимость создаётся сама; `dependsOn` нужен только для неочевидных связей. Независимые ресурсы и модули развёртываются параллельно. Модель порядка:

```csharp
var resources = new Dictionary<string, string[]>
{
    ["app"] = ["plan", "storage"], // app references the plan and the storage account
    ["plan"] = [],
    ["storage"] = [],
    ["alert"] = ["app"],
};

var done = new HashSet<string>();
for (var wave = 1; done.Count < resources.Count; wave++)
{
    var ready = resources.Keys.Where(r => !done.Contains(r) && resources[r].All(done.Contains)).Order().ToList();
    if (ready.Count == 0) throw new InvalidOperationException("circular dependency");
    Console.WriteLine($"wave {wave}: {string.Join(", ", ready)}");
    done.UnionWith(ready);
}
```

```text
wave 1: plan, storage
wave 2: app
wave 3: alert
```

## Циклы и условия

```bicep
param deployZone bool
param storageCount int = 3

resource zone 'Microsoft.Network/dnsZones@2023-07-01-preview' = if (deployZone) {
  name: 'contoso.example'
  location: 'global'
}

resource accounts 'Microsoft.Storage/storageAccounts@2025-06-01' = [for i in range(0, storageCount): {
  name: 'learn${i}${uniqueString(resourceGroup().id)}'
  location: resourceGroup().location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
}]
```

`@batchSize(n)` заставляет развёртывать элементы цикла порциями по `n` вместо одновременного запуска.

## What-if

What-if показывает, что изменится, не меняя ничего:

```console
$ az deployment group what-if --help
    az deployment group what-if : Execute a deployment What-If operation at resource group scope.
    --mode                         : The deployment mode.  Allowed values: Complete, Incremental.
    --result-format -r             : The format of What-If results.  Allowed values:
                                     FullResourcePayloads, ResourceIdOnly.  Default:
                                     FullResourcePayloads.
    Execute a deployment What-If operation at a resource group with ResourceIdOnly format.
        https://myresource/azuredeploy.json --parameters @myparameters.json --result-format
        ResourceIdOnly
```

Типы изменений: `Create`, `Modify`, `NoChange`, `Ignore` (есть в Azure, нет в файле), `Deploy`, `NoEffect` и `Delete` (только в complete mode). Модель сравнения:

```csharp
var actual = new Dictionary<string, string> { ["storage"] = "Standard_LRS", ["queue"] = "v1", ["manual-vm"] = "B2s" };
var desired = new Dictionary<string, string> { ["storage"] = "Standard_ZRS", ["queue"] = "v1", ["topic"] = "v1" };

foreach (var name in actual.Keys.Union(desired.Keys).Order())
{
    var change = (actual.TryGetValue(name, out var now), desired.TryGetValue(name, out var want)) switch
    {
        (false, true) => "Create",
        (true, false) => "Ignore",
        _ => now == want ? "NoChange" : $"Modify ({now} -> {want})",
    };
    Console.WriteLine($"{name,-10} {change}");
}
```

```text
manual-vm  Ignore
queue      NoChange
storage    Modify (Standard_LRS -> Standard_ZRS)
topic      Create
```

Настоящий what-if не вычисляет `newGuid()`, `utcNow()`, `listKeys()` и значения secure-параметров, может показывать ложные изменения («шум») и пропускать части шаблона. Это помощь ревью, а не гарантия.

## Секреты в параметрах

`@secure()` на параметре типа `string` или `object` не сохраняет значение в истории развёртываний и не пишет в логи. Но производные значения не скрываются: не выводите секрет через `output` и не складывайте его в имя. Лучше вообще не передавать секреты: ссылайтесь на Key Vault и используйте managed identity.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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

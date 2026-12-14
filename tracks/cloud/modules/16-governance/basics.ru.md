---
title: "16 · Управление и стандарты: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-08
---

# 16 · Управление и стандарты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Из чего складывается управление (governance).

## Иерархия

`management group → subscription → resource group → resource`. Роли и политики, назначенные выше, действуют на всё ниже. У каждого узла один родитель; под корнем **Tenant root group** — до шести уровней management groups. Назначения на корне действуют на весь каталог, поэтому там ставят только действительно общее.

Подписка — это граница расходов, квот и доступа: разные среды и крупные приложения обычно разносят по разным подпискам.

## Azure Policy

**Определение** — правило в JSON, **инициатива** — набор определений, **назначение** — применение к области (с возможными исключениями).

```json
{
  "if": {
    "allOf": [
      { "field": "type", "equals": "Microsoft.Storage/storageAccounts" },
      { "field": "location", "notIn": ["westeurope", "northeurope"] }
    ]
  },
  "then": { "effect": "deny" }
}
```

Это правило запрещает учётные записи хранения вне двух регионов. Чтобы увидеть логику, вычислим его моделью.

Директивы `using`:

```csharp
using System.Text.Json;
```

```csharp
var rule = JsonDocument.Parse("""
{ "if": { "allOf": [
      { "field": "type", "equals": "Microsoft.Storage/storageAccounts" },
      { "field": "location", "notIn": ["westeurope", "northeurope"] } ] },
  "then": { "effect": "deny" } }
""").RootElement;

(string Name, string Type, string Location)[] requests =
[
    ("logs", "Microsoft.Storage/storageAccounts", "westeurope"),
    ("dump", "Microsoft.Storage/storageAccounts", "eastus"),
    ("vm1", "Microsoft.Compute/virtualMachines", "eastus"),
];

foreach (var r in requests)
{
    var fields = new Dictionary<string, string> { ["type"] = r.Type, ["location"] = r.Location };
    var matched = Matches(rule.GetProperty("if"), fields);
    Console.WriteLine($"{r.Name,-5} {r.Location,-11} {(matched ? rule.GetProperty("then").GetProperty("effect").GetString() : "allowed")}");
}

// Only the operators this rule needs: a model, not the Azure Policy engine.
static bool Matches(JsonElement node, Dictionary<string, string> fields)
{
    if (node.TryGetProperty("allOf", out var all)) return all.EnumerateArray().All(n => Matches(n, fields));
    var value = fields[node.GetProperty("field").GetString()!];
    if (node.TryGetProperty("equals", out var equal)) return string.Equals(value, equal.GetString(), StringComparison.OrdinalIgnoreCase);
    return !node.GetProperty("notIn").EnumerateArray().Any(n => string.Equals(value, n.GetString(), StringComparison.OrdinalIgnoreCase));
}
```

```text
logs  westeurope  allowed
dump  eastus      deny
vm1   eastus      allowed
```

В отличие от RBAC политика действует и на владельца подписки: она проверяет не человека, а то, что он создаёт.

> ⚠️ Проверить: 

## Блокировки

**CanNotDelete** — читать и менять можно, удалить нельзя. **ReadOnly** — нельзя ни менять, ни удалять. Блокировка наследуется вниз и действует на всех, включая владельцев (но они могут её снять).

Блокировки действуют только на **control plane**: блокировка учётной записи хранения не мешает удалить blob. `ReadOnly` неожиданно ломает операции, выполняемые запросом POST, например получение ключей хранилища.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [14 · Безопасность](../../modules/14-security/overview.ru.md)
- [15 · Стоимость](../../modules/15-cost-management/overview.ru.md)
- [Namespaces и RBAC в Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Azure Policy](https://learn.microsoft.com/en-us/azure/governance/policy/overview)
- [Policy effects](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/effect-basics)
- [Definition structure](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/definition-structure-basics)
- [Compliance data](https://learn.microsoft.com/en-us/azure/governance/policy/how-to/get-compliance-data)
- [Resource locks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tags](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Azure landing zones](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/landing-zone/)
- [Azure Blueprints](https://learn.microsoft.com/en-us/azure/governance/blueprints/overview)

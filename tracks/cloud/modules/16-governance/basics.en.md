---
title: "16 · Governance: basics"
lang: en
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

# 16 · Governance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What governance is made of.

## Hierarchy

`management group → subscription → resource group → resource`. Roles and policies assigned higher apply to everything below. Each node has one parent; under the **Tenant root group** there can be up to six levels of management groups. Assignments at the root affect the whole directory, so put only truly universal things there.

A subscription is a boundary of spend, quotas and access: different environments and large applications usually go into different subscriptions.

## Azure Policy

A **definition** is a rule in JSON, an **initiative** a set of definitions, an **assignment** its application to a scope (with possible exclusions).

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

This rule forbids storage accounts outside two regions. To see the logic, let us evaluate it with a model.

The `using` directives:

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

Unlike RBAC, a policy also applies to the subscription owner: it checks not the person but what they create.

> ⚠️ Check: The rule was evaluated by a model supporting only `allOf`, `equals` and `notIn`. It was not assigned in Azure.

## Locks

**CanNotDelete** — read and modify, but no delete. **ReadOnly** — neither modify nor delete. A lock is inherited downwards and applies to everyone including owners (who can remove it).

Locks act only on the **control plane**: a lock on a storage account does not stop a blob being deleted. `ReadOnly` unexpectedly breaks operations performed as POST requests, such as listing storage keys.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [10 · Infrastructure as code](../../modules/10-infrastructure-as-code/overview.en.md)
- [14 · Security](../../modules/14-security/overview.en.md)
- [15 · Cost management](../../modules/15-cost-management/overview.en.md)
- [Kubernetes namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Azure Policy](https://learn.microsoft.com/en-us/azure/governance/policy/overview)
- [Policy effects](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/effect-basics)
- [Definition structure](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/definition-structure-basics)
- [Compliance data](https://learn.microsoft.com/en-us/azure/governance/policy/how-to/get-compliance-data)
- [Resource locks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tags](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Azure landing zones](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/landing-zone/)
- [Azure Blueprints](https://learn.microsoft.com/en-us/azure/governance/blueprints/overview)

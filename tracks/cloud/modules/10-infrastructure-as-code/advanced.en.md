---
title: "10 · Infrastructure as code: advanced"
lang: en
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

# 10 · Infrastructure as code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). How a description is applied.

## Dependencies and parallelism

If one resource uses another's symbolic name, the dependency is created automatically; `dependsOn` is only for non-obvious links. Independent resources and modules deploy in parallel. A model of the order:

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

## Loops and conditions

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

`@batchSize(n)` makes loop items deploy in batches of `n` instead of all at once.

## What-if

What-if shows what would change without changing anything:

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

Change types: `Create`, `Modify`, `NoChange`, `Ignore` (exists in Azure but not in the file), `Deploy`, `NoEffect` and `Delete` (complete mode only). A model of the comparison:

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

Real what-if does not evaluate `newGuid()`, `utcNow()`, `listKeys()` or secure parameter values, may report false changes (noise) and may skip parts of a template. It helps review; it is not a guarantee.

## Secrets in parameters

`@secure()` on a `string` or `object` parameter keeps the value out of deployment history and logs. Derived values are not hidden, though: do not `output` a secret or build a name from it. Better still, do not pass secrets at all: reference Key Vault and use managed identities.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [GitOps](../../../cicd/modules/13-gitops/overview.en.md)
- [Helm in Kubernetes](../../../kubernetes/modules/13-helm/overview.en.md)

## Sources

- [Bicep overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/overview)
- [Bicep file structure](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/file)
- [Parameters](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/parameters)
- [Modules](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/modules)
- [Existing resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/existing-resource)
- [What-if](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deploy-what-if)
- [Deployment stacks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deployment-stacks)
- [Terraform and Bicep](https://learn.microsoft.com/en-us/azure/developer/terraform/comparing-terraform-and-bicep)

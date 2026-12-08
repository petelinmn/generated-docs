---
title: "10 · Infrastructure as code: basics"
lang: en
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

# 10 · Infrastructure as code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The language and file structure.

## Why IaC

- Reproducibility: test and production from one description.
- Review and history: infrastructure changes are visible in pull requests.
- Recovery: an environment can be recreated.
- Fewer hand-tuned snowflakes.

Bicep compiles to an ARM template (JSON) and is applied through [Resource Manager](../01-cloud-fundamentals/advanced.en.md).

## A first Bicep file

An example from the documentation:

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

- `param` is an input, `var` a computation, `resource` a resource with type and API version, `output` a result.
- Decorators validate values: `@allowed`, `@minLength`, `@maxLength`, `@minValue`, `@maxValue`.
- `uniqueString(resourceGroup().id)` gives a stable suffix: a storage account name must be unique.

> ⚠️ Check: The Bicep files in this module were not compiled or deployed.

## Modules and existing resources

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

A module is a reusable file with its own parameters and outputs. `existing` refers to an already created resource without deploying it; if it is missing, the deployment fails.

## Related materials

- [Advanced theory](advanced.en.md)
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

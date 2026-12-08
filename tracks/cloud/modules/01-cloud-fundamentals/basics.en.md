---
title: "01 · Cloud and Azure fundamentals: basics"
lang: en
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

# 01 · Cloud and Azure fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Service models, the resource hierarchy and the first tools.

## Service models and responsibility

| Model | You manage | The provider manages | Azure example |
|---|---|---|---|
| IaaS | OS, runtime, application, network settings | hardware, hypervisor, datacenters | Virtual Machines |
| PaaS | the application and its settings | OS, runtime, platform scaling | App Service, Azure SQL Database |
| SaaS | settings and users | the whole application | Microsoft 365 |

This is the shared responsibility model. In every model you keep data, endpoints, accounts and access management. A leak through publicly open storage is your mistake, not the provider's.

## The resource hierarchy

| Level | Purpose |
|---|---|
| Management group | groups subscriptions; policies and permissions are assigned to it. The tree is up to six levels deep, not counting the root and subscriptions |
| Subscription | the boundary of billing and quotas |
| Resource group | resources sharing a lifecycle |
| Resource | the service itself: a machine, a storage account, a database |

Every resource lives in exactly one group, and deleting a group deletes everything in it. The group's region says where its metadata is stored; resources inside may be in other regions. Every resource has an identifier that mirrors the hierarchy:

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

## Regions and availability zones

- A **region** is a geographic location with datacenters. It determines latency, prices, the set of services and where data is stored.
- An **availability zone** is a logical grouping of one or more physically separate datacenters within a region.
- A **zonal** resource lives in one zone you choose and by itself does not survive that zone's failure. A **zone-redundant** resource is spread across zones by the service.
- Some regions are paired, but not all. A pair does not replicate your data by itself: only specific service features do, such as geo-redundant storage.

## Tools

You can manage through the portal, Azure CLI, Azure PowerShell, the SDKs and templates (Bicep, ARM). Commands without signing in:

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

There are several isolated clouds, each with its own endpoints. To work with a subscription you first run `az login`.

## Related materials

- [Advanced theory](advanced.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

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

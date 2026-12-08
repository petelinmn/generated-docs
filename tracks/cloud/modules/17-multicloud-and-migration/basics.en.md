---
title: "17 · Multicloud and migration: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 17 · Multicloud and migration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

How the clouds map to each other and which migration paths exist.

## Service mappings

| Task | Azure | AWS | Google Cloud |
|---|---|---|---|
| Virtual machines | Virtual Machines | EC2 | Compute Engine |
| Object storage | Blob Storage | S3 | Cloud Storage |
| Functions | Functions | Lambda | Cloud Functions |
| Kubernetes | AKS | EKS | GKE |
| Queues and topics | Service Bus, Queue Storage, Event Grid | SQS, SNS | Pub/Sub |
| NoSQL | Cosmos DB, Table Storage | DynamoDB | Firestore, Bigtable |
| Identity and access | Entra ID, Azure RBAC | IAM | IAM |

These are starting points, not one-to-one replacements: permission models, consistency, limits, prices and failure behaviour differ. Even a compatible API does not guarantee feature parity.

> ⚠️ Check: The Google Cloud mappings for Cloud Storage and IAM could not be confirmed from the Microsoft page (it was retrieved only in part).

## Migration strategies

First each application gets a verdict: **retire**, **retain**, **replace** (adopt a ready product) or **migrate**. For those that move, the Cloud Adoption Framework names five strategies:

| Strategy | What changes |
|---|---|
| Rehost | only the location: servers become virtual machines |
| Replatform | the platform, with small edits, e.g. VM → App Service |
| Refactor | the code, same architecture |
| Rearchitect | architecture and code |
| Rebuild | a new cloud-native solution instead of the old one |

## Tools

- **Azure Catalyst** is the new name (since November 2026) of Azure Migrate: discovery, readiness and cost assessment, migration of servers, databases and web apps. Documentation and parts of the tooling may still use the old name.
- **Azure Database Migration Service** moves databases to Azure SQL; online mode shortens downtime.
- **AzCopy** copies into Azure Storage, including from Amazon S3 and (in preview) from Google Cloud Storage; above 1 TB Microsoft recommends Azure Storage Mover.
- **Data Box** ships large volumes physically.

> ⚠️ Check: The migration tools were not run.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [09 · Containers](../../modules/09-containers/overview.en.md)
- [10 · Infrastructure as code](../../modules/10-infrastructure-as-code/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Select a migration strategy](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/plan/select-cloud-migration-strategy)
- [Azure Catalyst](https://azure.microsoft.com/en-us/products/catalyst)
- [Azure Migrate documentation](https://learn.microsoft.com/en-us/azure/migrate/migrate-services-overview)
- [Database Migration Service](https://learn.microsoft.com/en-us/azure/dms/dms-overview)
- [AWS to Azure](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)
- [AzCopy](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azcopy-v10)

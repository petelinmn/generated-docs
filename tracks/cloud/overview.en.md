---
title: "Cloud"
lang: en
track: cloud
kind: track
doc: overview
slug: cloud
tags: [cloud, azure, aws, gcp, infrastructure]
versions: "Microsoft Azure; Azure CLI 2.90.0; Azurite 3.38.0; .NET 11"
default_level: 4
status: draft
updated: 2026-12-07
---

# Cloud

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A cloud platform provides compute, storage, networking and ready-made services on demand through an API, and you pay for what you consume. The track is built around Microsoft Azure; AWS and Google Cloud appear in mapping tables so that the knowledge transfers between providers. Example applications are in C#/.NET.

**Prerequisites:** basic networking, a Linux command line and one programming language; the [Docker](../docker/overview.en.md) and [C#](../csharp/overview.en.md) tracks help.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Resource management | Azure CLI (`az`); real commands need an Azure subscription |
| Infrastructure as code | Bicep (`az bicep`) |
| Local storage emulation | Azurite: `npm install azurite`, run with `npx azurite` |
| SDK | .NET 11 and the `Azure.*` packages |
| Module code | levels 1–4 have no `code/`: examples live in the documents |
| Level 6 tests | xUnit v3, `dotnet test`; emulator tests are skipped when it is not running |

> The track was checked without an Azure subscription. Everything that can run locally (SDK against emulators, CLI help, calculations) was run; the behaviour of the cloud services themselves follows the official documentation and is marked `⚠️ Check`.

> Cloud resources cost money for as long as they exist. Experiment in a separate resource group, delete it afterwards and set up a budget with alerts.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Cloud and Azure fundamentals](modules/01-cloud-fundamentals/overview.en.md) — service models, shared responsibility, regions and zones, resource hierarchy, Resource Manager
- [02 · Identity and access](modules/02-identity-and-access/overview.en.md) — Microsoft Entra ID, principals, managed identity, RBAC, `DefaultAzureCredential`
- [03 · Compute](modules/03-compute/overview.en.md) — virtual machines, scale sets, App Service, Container Apps, Functions: how to choose
- [04 · Storage](modules/04-storage/overview.en.md) — Blob, Queue, Table, Files, disks, redundancy, access tiers, SAS
- [05 · Networking](modules/05-networking/overview.en.md) — VNet, subnets, NSG, private endpoints, load balancers, DNS

### Part 2. Advanced topics

- [06 · Databases](modules/06-databases/overview.en.md) — Azure SQL, PostgreSQL, Cosmos DB, partitioning and consistency
- [07 · Messaging](modules/07-messaging/overview.en.md) — Service Bus, Event Grid, Event Hubs, Storage Queues
- [08 · Serverless](modules/08-serverless/overview.en.md) — Azure Functions, triggers and bindings, plans, Durable Functions
- [09 · Containers](modules/09-containers/overview.en.md) — Container Registry, Container Apps, AKS
- [10 · Infrastructure as code](modules/10-infrastructure-as-code/overview.en.md) — ARM, Bicep, modules, what-if, comparison with Terraform
- [11 · Secrets and configuration](modules/11-secrets-and-configuration/overview.en.md) — Key Vault, App Configuration, rotation
- [12 · Observability](modules/12-observability/overview.en.md) — Azure Monitor, Application Insights, KQL, OpenTelemetry

### Part 3. Expert topics

- [13 · Reliability and disaster recovery](modules/13-reliability-and-disaster-recovery/overview.en.md) — SLAs, zones and regions, RPO and RTO, backups
- [14 · Security](modules/14-security/overview.en.md) — defence in depth, network isolation, encryption, Defender for Cloud
- [15 · Cost](modules/15-cost-management/overview.en.md) — pricing models, reservations and spot, budgets, FinOps
- [16 · Governance](modules/16-governance/overview.en.md) — management groups, Azure Policy, tags, landing zones
- [17 · Multicloud and migration](modules/17-multicloud-and-migration/overview.en.md) — AWS and GCP mappings, portability, migration strategies

## Related tracks

- [System Design](../system-design/overview.en.md) — the principles cloud services implement
- [Docker](../docker/overview.en.md) and [Kubernetes](../kubernetes/overview.en.md) — containers and orchestration
- [CI/CD](../cicd/overview.en.md) — delivering changes to the cloud
- [C#](../csharp/overview.en.md) — the language of the examples
- [Identity · Identity providers](../identity/modules/08-identity-providers/overview.en.md)
- [Infrastructure security: cloud security](../infrastructure-security/modules/07-cloud-security/overview.en.md)
- [Observability](../observability/overview.en.md)

## Sources

- [Azure fundamentals documentation](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/azure-setup-guide/organize-resources)
- [Azure Architecture Center](https://learn.microsoft.com/en-us/azure/architecture/guide/)
- [AWS to Azure services comparison](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)

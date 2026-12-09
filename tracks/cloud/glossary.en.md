---
title: "Glossary: Cloud"
lang: en
track: cloud
kind: track
doc: glossary
slug: cloud
tags: [cloud, glossary]
versions: "Microsoft Azure; Azure CLI 2.90.0; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-09
---

# Glossary: Cloud

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Subscription

<!-- match: subscription, subscriptions -->

An Azure container for resources and billing; a boundary of access and quotas. [More](modules/01-cloud-fundamentals/basics.en.md)

## Resource group

<!-- match: resource group, resource groups -->

A logical folder for resources with a shared lifecycle; deleting the group deletes everything inside. [More](modules/01-cloud-fundamentals/basics.en.md)

## Region

<!-- match: region, regions -->

A geographic area with one or more data centres. [More](modules/01-cloud-fundamentals/basics.en.md)

## Availability zone

<!-- match: availability zone, availability zones -->

A physically separate data centre inside a region with its own power and network. [More](modules/13-reliability-and-disaster-recovery/basics.en.md)

## Shared responsibility

<!-- match: shared responsibility -->

The provider secures the cloud, the customer secures what runs in it. [More](modules/01-cloud-fundamentals/basics.en.md)

## IaaS, PaaS, SaaS

<!-- match: =IaaS, =PaaS, =SaaS, =FaaS -->

Service models: virtual machines, an application platform, ready-made software, functions. [More](modules/01-cloud-fundamentals/basics.en.md)

## Entra ID

<!-- match: entra id, azure ad, azure active directory -->

Microsoft's cloud identity service: users, applications, authentication. [More](modules/02-identity-and-access/basics.en.md)

## RBAC

<!-- match: =RBAC, role-based access control -->

Access via roles: an assignment links a principal, a role and a scope. [More](modules/02-identity-and-access/basics.en.md)

## Managed identity

<!-- match: managed identity, managed identities -->

An identity Azure creates and rotates for a resource; no secrets in code. [More](modules/02-identity-and-access/basics.en.md)

## Service principal

<!-- match: service principal, service principals -->

An application's account in the directory under which it accesses resources. [More](modules/02-identity-and-access/basics.en.md)

## Virtual machine

<!-- match: virtual machine, virtual machines, =VM, =VMs -->

An emulated computer with its own OS that you administer yourself. [More](modules/03-compute/basics.en.md)

## Scaling

<!-- match: autoscale, autoscaling, scale set, scale sets, vmss -->

Automatically changing the number of instances according to load. [More](modules/03-compute/basics.en.md)

## Blob Storage

<!-- match: blob storage, blob, blobs -->

Object storage for large unstructured data: files, images, backups. [More](modules/04-storage/basics.en.md)

## Access tier

<!-- match: access tier, access tiers -->

Hot, cool and archive tiers: the rarer the access, the cheaper the storage and the costlier the access. [More](modules/04-storage/basics.en.md)

## Redundancy

<!-- match: redundancy, lrs, zrs, grs, gzrs -->

How many data copies are kept and where: in one data centre, across zones or in another region. [More](modules/04-storage/basics.en.md)

## Virtual network

<!-- match: virtual network, vnet, vnets -->

An isolated private network in the cloud with subnets and routing rules. [More](modules/05-networking/basics.en.md)

## NSG

<!-- match: =NSG, network security group -->

A set of rules that allow or deny traffic to a subnet or network interface. [More](modules/05-networking/basics.en.md)

## Private Endpoint

<!-- match: private endpoint, private endpoints, private link -->

A private IP address in your network for a cloud service so traffic does not cross the internet. [More](modules/05-networking/basics.en.md)

## Load balancer

<!-- match: load balancer, application gateway, front door -->

Distributes incoming traffic across several instances. [More](modules/05-networking/basics.en.md)

## Cosmos DB

<!-- match: cosmos db, cosmosdb -->

Azure's globally distributed multi-model NoSQL database with tunable consistency. [More](modules/06-databases/basics.en.md)

## Request units

<!-- match: request units, request unit, =RU, =RUs -->

Cosmos DB's performance currency: an operation's cost is expressed in RUs. [More](modules/06-databases/basics.en.md)

## Service Bus

<!-- match: service bus, event grid, event hubs, storage queue -->

Azure messaging services: queues and topics (Service Bus), events (Event Grid), streams (Event Hubs). [More](modules/07-messaging/basics.en.md)

## Dead-letter queue

<!-- match: dead-letter queue, dead-letter, dlq -->

A sub-queue for messages that could not be processed. [More](modules/07-messaging/basics.en.md)

## Serverless

<!-- match: serverless, azure functions -->

The platform manages servers and scale; you pay for execution. [More](modules/08-serverless/basics.en.md)

## Cold start

<!-- match: cold start, cold starts -->

The delay of the first call while the platform prepares a new instance. [More](modules/08-serverless/basics.en.md)

## Trigger and binding

<!-- match: trigger, triggers, `binding`, bindings -->

A trigger starts a function on an event; a binding connects input and output data. [More](modules/08-serverless/basics.en.md)

## Container Apps

<!-- match: container apps, azure container apps, aks, azure kubernetes service -->

Managed Azure platforms for containers: Container Apps is simpler, AKS is full Kubernetes. [More](modules/09-containers/basics.en.md)

## Container registry

<!-- match: container registry, acr -->

A store for container images (Azure Container Registry). [More](modules/09-containers/basics.en.md)

## Infrastructure as code

<!-- match: infrastructure as code, =IaC -->

Describing infrastructure in files that are versioned and applied automatically. [More](modules/10-infrastructure-as-code/basics.en.md)

## Bicep

<!-- match: bicep, arm template, arm templates, terraform -->

Azure's declarative language for describing resources; it compiles to ARM templates. Terraform is a cross-cloud alternative. [More](modules/10-infrastructure-as-code/basics.en.md)

## Key Vault

<!-- match: key vault -->

A service for storing secrets, keys and certificates with access auditing. [More](modules/11-secrets-and-configuration/basics.en.md)

## App Configuration

<!-- match: app configuration, feature flag, feature flags -->

A central store for settings and feature flags that change without a deployment. [More](modules/11-secrets-and-configuration/basics.en.md)

## Azure Monitor

<!-- match: azure monitor, application insights, log analytics, kql -->

Collection of metrics and logs, tracing and alerts; queries are written in KQL. [More](modules/12-observability/basics.en.md)

## SLA, RTO and RPO

<!-- match: =SLA, =RTO, =RPO -->

SLA is the promised availability; RTO the tolerable recovery time; RPO the tolerable data loss measured in time. [More](modules/13-reliability-and-disaster-recovery/basics.en.md)

## Disaster recovery

<!-- match: disaster recovery, =DR, failover -->

The plan and mechanisms for resuming work after losing a region or service. [More](modules/13-reliability-and-disaster-recovery/basics.en.md)

## Microsoft Defender

<!-- match: defender for cloud, microsoft defender, zero trust -->

Defender for Cloud assesses posture and detects threats; zero trust is the "never trust by default" approach. [More](modules/14-security/basics.en.md)

## Cost management

<!-- match: cost management, budget, budgets, reserved instances -->

Budgets, alerts and spend analysis; reservations lower the price in return for a term commitment. [More](modules/15-cost-management/basics.en.md)

## Azure Policy

<!-- match: azure policy, management group, management groups, landing zone -->

Rules that check and constrain resource configuration; management groups gather subscriptions. [More](modules/16-governance/basics.en.md)

## Multicloud

<!-- match: multicloud, multi-cloud, lift and shift -->

Using several cloud providers; lift and shift is moving an application without redesign. [More](modules/17-multicloud-and-migration/basics.en.md)

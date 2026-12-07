---
title: "17 · Multicloud and migration"
lang: en
track: cloud
kind: module
doc: overview
slug: 17-multicloud-and-migration
part: 3
levels: [1, 2, 3, 4]
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 17 · Multicloud and migration

🌐 [Русский](overview.ru.md) · **English**

> Clouds offer similar services and differ in the details. Multicloud is a price paid for a specific requirement, not free insurance. Migration is not copying servers but a decision per application.

## In short

A portable interface and data verification during a move were checked against the Azurite emulator. AWS, Google Cloud and migration tools were not used.

## Key ideas

- Similar names do not mean similar behaviour.
- Portability costs money: buy it where it is needed.
- Every application gets its own strategy, including "switch it off".
- Data moves slower and harder than code.
- A migration needs a way back and a verification of the result.

## Minimal example

```text
inventory ──► for each application: retire | retain | replace | migrate
                                                          │
                     rehost · replatform · refactor · rearchitect · rebuild
                                                          ▼
              pilot ──► waves ──► bulk copy ──► sync ──► cutover ──► check
```

## When to use and when not

| Situation | Sensible move |
|---|---|
| A datacentre must be vacated urgently | rehost, improve later |
| An app on an ordinary database and web server | replatform to managed services |
| Nobody needs the app | retire |
| A ready SaaS exists | replace |
| A customer requires two clouds | a portable core, verified in both |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | AWS and GCP mappings, migration strategies |
| [2. Advanced theory](advanced.en.md) | portability, data transfer, cutover |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 17-multicloud-and-migration level 5` |
| 6. Tests | not created yet — `/learn cloud 17-multicloud-and-migration level 6` |

## Related materials

- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [09 · Containers](../../modules/09-containers/overview.en.md)
- [10 · Infrastructure as code](../../modules/10-infrastructure-as-code/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

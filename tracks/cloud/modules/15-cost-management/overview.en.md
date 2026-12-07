---
title: "15 · Cost management"
lang: en
track: cloud
kind: module
doc: overview
slug: 15-cost-management
part: 3
levels: [1, 2, 3, 4]
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-07
---

# 15 · Cost management

🌐 [Русский](overview.ru.md) · **English**

> In the cloud engineers create spend with every resource they create. Cost management is visibility (who spends on what), then optimization, and only then commitment discounts.

## In short

Prices come from a real query to the public Azure Retail Prices API on 7 December 2026. No bills, budgets or reservation purchases were involved.

## Key ideas

- You pay for what is allocated, not only for what is used.
- A VM shut down inside the OS still costs money: deallocate it.
- A budget notifies but stops nothing.
- Remove waste and right-size first, commit afterwards.
- Without tags and structure nobody knows whose spend it is.

## Minimal example

```bash
# Stops paying for compute (disks and public IPs are still billed)
az vm deallocate --resource-group shop-dev --name build-agent
```

## When to use and when not

| Workload | Pricing model |
|---|---|
| Spiky, unpredictable | pay-as-you-go with autoscaling |
| Steady, of a known size | reservation |
| Steady but moving between services and regions | savings plan |
| Interruptible: batch, CI | spot |
| Development and test | a shutdown schedule |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what the bill consists of, pricing models, budgets |
| [2. Advanced theory](advanced.en.md) | cost allocation, optimization, FinOps |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 15-cost-management level 5` |
| 6. Tests | not created yet — `/learn cloud 15-cost-management level 6` |

## Related materials

- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [12 · Observability](../../modules/12-observability/overview.en.md)
- [Kubernetes requests and limits](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Cloud: governance](../16-governance/overview.en.md)

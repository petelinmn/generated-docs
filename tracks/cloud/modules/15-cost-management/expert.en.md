---
title: "15 · Cost management: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 15-cost-management
part: 3
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-08
---

# 15 · Cost management: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The order of optimization and running the process.

## Order of work

1. See: break down by service, team, environment.
2. Delete the forgotten: unattached disks, old snapshots, empty App Service plans, test environments.
3. Switch off on a schedule what is only needed by day.
4. Right-size from metrics and set up autoscaling.
5. Change the architecture where the expense is permanent: storage tiers, caching, serverless, log volume.
6. Only then buy reservations and savings plans for the steady remainder.

## FinOps

A practice in which engineering, finance and the business share responsibility for spend. Three phases in a loop: **Inform** (visibility, allocation, forecasting), **Optimize** (cutting waste), **Operate** (metrics and policies). The useful metric is not the total bill but unit cost: per order, per user, per thousand requests.

## Common mistakes and equivalents

- "The VM is off" — but not deallocated.
- A reservation bought before right-sizing.
- A budget treated as a spending cap.
- Debug-level logs in production.
- Optimizing compute when the money is in traffic or storage.

| Azure | AWS | Google Cloud |
|---|---|---|
| Cost Management | Cost Explorer, Budgets | Cloud Billing |
| Reservations | Reserved Instances | committed use discounts |
| Savings plan | Savings Plans | flexible committed use discounts |
| Spot VMs | Spot Instances | Spot VMs |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. Do you pay for a VM shut down from the OS?</summary>

Yes, until deallocated.

→ [basics](basics.en.md#what-the-bill-consists-of)

</details>

<details><summary>2. Is inbound traffic free?</summary>

Yes.

→ [basics](basics.en.md#what-the-bill-consists-of)

</details>

<details><summary>3. Where to get prices programmatically without signing in?</summary>

The Azure Retail Prices API.

→ [basics](basics.en.md#pricing-models-with-real-prices)

</details>

<details><summary>4. Does a budget stop resources?</summary>

No.

→ [basics](basics.en.md#budgets-and-alerts)

</details>

<details><summary>5. When is a reservation a loss?</summary>

When the resource runs less than break-even.

→ [advanced](advanced.en.md#reservations)

</details>

<details><summary>6. Savings plan versus reservation?</summary>

An hourly amount, more flexible, usually a smaller discount.

→ [advanced](advanced.en.md#savings-plans)

</details>

<details><summary>7. What suits spot?</summary>

Interruptible, repeatable work.

→ [advanced](advanced.en.md#spot)

</details>

<details><summary>8. Do resources inherit group tags?</summary>

No.

→ [advanced](advanced.en.md#whose-spend-is-it)

</details>

<details><summary>9. What before buying reservations?</summary>

Remove waste and right-size.

→ [expert](expert.en.md#order-of-work)

</details>

<details><summary>10. What is unit cost?</summary>

Cost per unit of business output.

→ [expert](expert.en.md#finops)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [12 · Observability](../../modules/12-observability/overview.en.md)
- [Kubernetes requests and limits](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [Budgets](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets)
- [Reservations](https://learn.microsoft.com/en-us/azure/cost-management-billing/reservations/save-compute-costs-reservations)
- [Savings plan for compute](https://learn.microsoft.com/en-us/azure/cost-management-billing/savings-plan/savings-plan-compute-overview)
- [Spot VMs](https://learn.microsoft.com/en-us/azure/virtual-machines/spot-vms)
- [VM states and billing](https://learn.microsoft.com/en-us/azure/virtual-machines/states-billing)
- [Bandwidth pricing](https://azure.microsoft.com/en-us/pricing/details/bandwidth/)
- [Retail Prices API](https://learn.microsoft.com/en-us/rest/api/cost-management/retail-prices/azure-retail-prices)
- [Tag inheritance](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/enable-tag-inheritance)
- [FinOps Framework](https://learn.microsoft.com/en-us/cloud-computing/finops/framework/finops-framework)

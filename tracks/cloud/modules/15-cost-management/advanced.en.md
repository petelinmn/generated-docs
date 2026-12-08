---
title: "15 · Cost management: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 15-cost-management
part: 3
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-08
---

# 15 · Cost management: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Commitments, spot and cost allocation.

## Reservations

A 1- or 3-year commitment in exchange for a discount (up to 72% off pay-as-you-go). It is tied to a resource type, usually to size and region, and applies automatically to matching usage. For VMs it covers compute only — not the Windows licence, disks or network. Break-even with the prices above:

```csharp
const decimal onDemand = 83.95m, reserved = 51.83m; // USD per month, from the output above

foreach (var share in new[] { 0.30m, 0.60m, 0.65m, 1.00m })
{
    var payg = onDemand * share; // pay only while it runs
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
        $"runs {share,4:P0}: pay-as-you-go {payg,6:F2}, reserved {reserved:F2} -> {(payg < reserved ? "pay-as-you-go" : "reservation")}"));
}
```

```text
runs 30 %: pay-as-you-go  25.19, reserved 51.83 -> pay-as-you-go
runs 60 %: pay-as-you-go  50.37, reserved 51.83 -> pay-as-you-go
runs 65 %: pay-as-you-go  54.57, reserved 51.83 -> reservation
runs 100 %: pay-as-you-go  83.95, reserved 51.83 -> reservation
```

A reservation pays off only if the machine runs more than about 62% of the time. For a VM switched off at night and weekends it may cost more.

## Savings plans

A commitment to spend a fixed amount **per hour** for 1 or 3 years. It applies across compute services and regions, usually with a smaller discount than a reservation. A model:

```csharp
// A savings plan is a fixed amount of money per hour: unused commitment is lost.
const decimal commitment = 10m;
decimal[] usage = [4m, 10m, 16m]; // discounted value of eligible usage in three hours

foreach (var hour in usage)
{
    var covered = Math.Min(hour, commitment);
    Console.WriteLine($"usage {hour,2}: covered {covered,2}, wasted {commitment - covered}, over the commitment {hour - covered}");
}
```

```text
usage  4: covered  4, wasted 6, over the commitment 0
usage 10: covered 10, wasted 0, over the commitment 0
usage 16: covered 10, wasted 0, over the commitment 6
```

What an hour leaves unused does not carry over; a purchased plan cannot be cancelled or refunded. Reservations can be exchanged and refunded, within limits.

## Spot

Spare capacity at a discount with no guarantees: no SLA, and about 30 seconds of notice before eviction. The **Deallocate** policy (the default) keeps the disks, which you pay for; **Delete** removes everything. It suits work that can be interrupted and repeated: idempotent queue jobs, builds, batch computation.

## Whose spend is it

The structure of subscriptions and resource groups plus mandatory tags (`team`, `env`, `app`). Group tags are **not inherited by resources**. Cost Management can enable *tag inheritance* — subscription and group tags are then added to usage records (not to the resources). Shared costs (network, monitoring, a cluster) are split by an agreed rule.

> ⚠️ Check: That resources do not inherit group tags is general Azure behaviour; the tag inheritance setting was not enabled.

## Related materials

- [Expert theory](expert.en.md)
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

---
title: "15 · Cost management: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 15-cost-management
part: 3
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-08
---

# 15 · Cost management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What you pay for and which ways of paying exist.

## What the bill consists of

- **Compute**: time of allocated resources (VMs, instances, vCores) or of execution.
- **Storage**: volume, access tier, operations, snapshots and backups.
- **Traffic**: inbound is free; outbound to the internet is free up to 100 GB a month and billed beyond; between regions it is billed.
- **Managed services**: gateways, firewalls, public IPs, logs — often larger than expected.

Virtual machine states: **Stopped (allocated)** — shut down from the OS, compute is billed; **Stopped (deallocated)** — not billed, but disks and network resources still cost money.

## Pricing models with real prices

One and the same virtual machine (Linux, `Standard_D2s_v5`, West Europe).

The `using` directives:

```csharp
using System.Globalization;
using System.Text.Json;
```

```csharp
// Public price list: no sign-in, no subscription.
using var http = new HttpClient();
var filter = "armRegionName eq 'westeurope' and armSkuName eq 'Standard_D2s_v5' and serviceName eq 'Virtual Machines'";
var url = "https://prices.azure.com/api/retail/prices?api-version=2023-01-01-preview&$filter=" + Uri.EscapeDataString(filter);
using var json = JsonDocument.Parse(await http.GetStringAsync(url));

var linux = json.RootElement.GetProperty("Items").EnumerateArray()
    .Where(i => !i.GetProperty("productName").GetString()!.Contains("Windows"))
    .Where(i => !i.GetProperty("skuName").GetString()!.Contains("Low Priority"))
    .ToArray();
decimal Price(JsonElement i) => i.GetProperty("retailPrice").GetDecimal();
bool Spot(JsonElement i) => i.GetProperty("skuName").GetString()!.Contains("Spot");
string Type(JsonElement i) => i.GetProperty("type").GetString()!;

const int hours = 730;
var onDemand = Price(linux.Single(i => Type(i) == "Consumption" && !Spot(i))) * hours;
var spot = Price(linux.Single(i => Type(i) == "Consumption" && Spot(i))) * hours;
Show("pay-as-you-go", onDemand);
Show("spot", spot);
foreach (var r in linux.Where(i => Type(i) == "Reservation").OrderBy(i => i.GetProperty("reservationTerm").GetString()))
{
    // A reservation is priced for the whole term.
    var term = r.GetProperty("reservationTerm").GetString()!;
    var months = term.StartsWith('1') ? 12 : 36;
    Show($"reserved, {term}", Price(r) / months);
}

void Show(string name, decimal monthly) => Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
    $"{name,-20} {monthly,7:F2} USD/month  {(1 - monthly / onDemand) * 100,3:F0}% off"));
```

```text
pay-as-you-go          83.95 USD/month    0% off
spot                   15.51 USD/month   82% off
reserved, 1 Year       51.83 USD/month   38% off
reserved, 3 Years      33.17 USD/month   60% off
```

The output was taken on 7 December 2026; prices change and your agreement may differ. This is compute only, without disks and traffic.

## Budgets and alerts

A budget is set on a scope (subscription, resource group and others) monthly, quarterly or yearly, with thresholds on **actual** or **forecast** cost. It **does not stop resources**: it sends email and can trigger an action group, and the automation is yours to write. Cost data usually appears after 8–24 hours, so a budget is no protection against a sudden spike.

> ⚠️ Check: No budgets were created.

## Related materials

- [Advanced theory](advanced.en.md)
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

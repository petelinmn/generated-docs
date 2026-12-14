---
title: "15 · Стоимость: базовая теория"
lang: ru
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

# 15 · Стоимость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

За что вы платите и какие есть способы оплаты.

## Из чего складывается счёт

- **Вычисления**: время выделенных ресурсов (ВМ, экземпляры, vCore) или выполнения.
- **Хранение**: объём, уровень доступа, операции, снимки и копии.
- **Трафик**: входящий бесплатен; исходящий в интернет бесплатен до 100 ГБ в месяц, дальше платный; между регионами платный.
- **Управляемые сервисы**: шлюзы, firewall, публичные IP, логи — часто заметнее, чем ожидают.

Состояния виртуальной машины: **Stopped (allocated)** — выключена из ОС, вычисления оплачиваются; **Stopped (deallocated)** — не оплачиваются, но диски и сетевые ресурсы продолжают стоить.

## Модели оплаты на настоящих ценах

Одна и та же виртуальная машина (Linux, `Standard_D2s_v5`, West Europe).

Директивы `using`:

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

Вывод получен 7 декабря 2026 года; цены меняются, а в вашем договоре могут отличаться. Это только вычисления, без дисков и трафика.

## Бюджеты и оповещения

Бюджет задаётся на область (подписка, resource group и другие) на месяц, квартал или год, с порогами по **фактическим** или **прогнозируемым** расходам. Он **не останавливает ресурсы**: отправляет письма и может запустить action group, а автоматизацию пишете вы. Данные о расходах появляются обычно через 8–24 часа, поэтому бюджет — не защита от мгновенного всплеска.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [12 · Наблюдаемость](../../modules/12-observability/overview.ru.md)
- [Requests и limits в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Budgets](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets)
- [Reservations](https://learn.microsoft.com/en-us/azure/cost-management-billing/reservations/save-compute-costs-reservations)
- [Savings plan for compute](https://learn.microsoft.com/en-us/azure/cost-management-billing/savings-plan/savings-plan-compute-overview)
- [Spot VMs](https://learn.microsoft.com/en-us/azure/virtual-machines/spot-vms)
- [VM states and billing](https://learn.microsoft.com/en-us/azure/virtual-machines/states-billing)
- [Bandwidth pricing](https://azure.microsoft.com/en-us/pricing/details/bandwidth/)
- [Retail Prices API](https://learn.microsoft.com/en-us/rest/api/cost-management/retail-prices/azure-retail-prices)
- [Tag inheritance](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/enable-tag-inheritance)
- [FinOps Framework](https://learn.microsoft.com/en-us/cloud-computing/finops/framework/finops-framework)

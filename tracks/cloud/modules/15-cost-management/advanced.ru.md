---
title: "15 · Стоимость: продвинутая теория"
lang: ru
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

# 15 · Стоимость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Резервы

Обязательство на 1 или 3 года в обмен на скидку (до 72% от pay-as-you-go). Привязано к типу ресурса, как правило к размеру и региону, скидка применяется автоматически к подходящему использованию. Для ВМ покрывает только вычисления — не ОС Windows, не диски и не сеть. Точка окупаемости на ценах выше:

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

Резерв окупается, только если машина работает больше примерно 62% времени. Для ВМ, выключаемой на ночь и выходные, он может быть дороже.

## Savings plan

Обязательство тратить фиксированную сумму **в час** на 1 или 3 года. Действует на разные вычислительные сервисы и регионы, скидка обычно меньше, чем у резерва. Модель:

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

Неиспользованное за час не переносится; купленный план нельзя отменить или вернуть. Резервы обменять и вернуть можно, с ограничениями.

## Spot

Свободные мощности со скидкой без гарантий: SLA нет, перед вытеснением даётся около 30 секунд. Политика **Deallocate** (по умолчанию) оставляет диски, за которые вы платите; **Delete** удаляет всё. Подходит для работы, которую можно прервать и повторить: идемпотентные задания из очереди, сборки, пакетные расчёты.

## Чьи это расходы

Структура подписок и resource group плюс обязательные теги (`team`, `env`, `app`). Теги группы **не наследуются ресурсами**. В Cost Management можно включить *tag inheritance* — тогда теги подписки и группы добавляются в записи об использовании (не на сами ресурсы). Общие расходы (сеть, мониторинг, кластер) распределяют по договорённому правилу.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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

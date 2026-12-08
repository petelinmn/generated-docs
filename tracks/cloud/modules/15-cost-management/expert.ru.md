---
title: "15 · Стоимость: экспертная теория"
lang: ru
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

# 15 · Стоимость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Порядок действий

1. Увидеть: разрез по сервисам, командам, средам.
2. Удалить забытое: неподключённые диски, старые снимки, пустые планы App Service, тестовые окружения.
3. Выключать по расписанию то, что нужно днём.
4. Подобрать размер по метрикам, настроить автомасштабирование.
5. Изменить архитектуру там, где дорогое — постоянно: уровни хранения, кэш, serverless, объём логов.
6. Только затем покупать резервы и savings plan на устойчивый остаток.

## FinOps

Практика, в которой инженеры, финансы и бизнес вместе отвечают за расходы. Три фазы по кругу: **Inform** (видимость, распределение, прогноз), **Optimize** (снижение потерь), **Operate** (метрики и правила). Полезная метрика — не общий счёт, а стоимость единицы: заказа, пользователя, тысячи запросов.

## Частые ошибки и соответствия

- «ВМ выключена» — но не deallocated.
- Резерв куплен до подбора размера.
- Бюджет считают ограничителем расходов.
- Логи уровня Debug в production.
- Оптимизация вычислений при расходах, сидящих в трафике или хранении.

| Azure | AWS | Google Cloud |
|---|---|---|
| Cost Management | Cost Explorer, Budgets | Cloud Billing |
| Reservations | Reserved Instances | committed use discounts |
| Savings plan | Savings Plans | flexible committed use discounts |
| Spot VMs | Spot Instances | Spot VMs |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Платите ли за выключенную из ОС ВМ?</summary>

Да, пока она не deallocated.

→ [основы](basics.ru.md#из-чего-складывается-счёт)

</details>

<details><summary>2. Бесплатен ли входящий трафик?</summary>

Да.

→ [основы](basics.ru.md#из-чего-складывается-счёт)

</details>

<details><summary>3. Где взять цены программно без входа?</summary>

Azure Retail Prices API.

→ [основы](basics.ru.md#модели-оплаты-на-настоящих-ценах)

</details>

<details><summary>4. Останавливает ли бюджет ресурсы?</summary>

Нет.

→ [основы](basics.ru.md#бюджеты-и-оповещения)

</details>

<details><summary>5. Когда резерв невыгоден?</summary>

Когда ресурс работает меньше точки окупаемости.

→ [продвинутая](advanced.ru.md#резервы)

</details>

<details><summary>6. Чем savings plan отличается от резерва?</summary>

Сумма в час, гибче, обычно меньше скидка.

→ [продвинутая](advanced.ru.md#savings-plan)

</details>

<details><summary>7. Что подходит для spot?</summary>

Прерываемая повторяемая работа.

→ [продвинутая](advanced.ru.md#spot)

</details>

<details><summary>8. Наследуют ли ресурсы теги группы?</summary>

Нет.

→ [продвинутая](advanced.ru.md#чьи-это-расходы)

</details>

<details><summary>9. Что делать до покупки резервов?</summary>

Убрать лишнее и подобрать размер.

→ [эксперт](expert.ru.md#порядок-действий)

</details>

<details><summary>10. Что такое unit cost?</summary>

Стоимость единицы бизнес-результата.

→ [эксперт](expert.ru.md#finops)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

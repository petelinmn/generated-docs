---
title: "15 · Стоимость"
lang: ru
track: cloud
kind: module
doc: overview
slug: 15-cost-management
part: 3
levels: [1, 2, 3, 4]
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-04
---

# 15 · Стоимость

🌐 **Русский** · [English](overview.en.md)

> В облаке расходы создают инженеры каждым созданным ресурсом. Управление стоимостью — это видимость (кто и на что тратит), затем оптимизация и только потом скидки за обязательства.

## Коротко

Цены взяты настоящим запросом к публичному Azure Retail Prices API 7 декабря 2026 года. Счета, бюджеты и покупки резервов не использовались.

## Ключевые идеи

- Платят за выделенное, а не только за использованное.
- Остановленная в ОС ВМ продолжает стоить денег: нужен deallocate.
- Бюджет сообщает, но ничего не останавливает.
- Сначала убрать лишнее и подобрать размер, потом резервировать.
- Без тегов и структуры непонятно, чьи это расходы.

## Минимальный пример

```bash
# Stops paying for compute (disks and public IPs are still billed)
az vm deallocate --resource-group shop-dev --name build-agent
```

## Когда использовать и когда нет

| Нагрузка | Модель оплаты |
|---|---|
| Неровная, непредсказуемая | pay-as-you-go и автомасштабирование |
| Постоянная, известного размера | reservation |
| Постоянная, но меняет сервисы и регионы | savings plan |
| Прерываемая: пакетная, CI | spot |
| Разработка и тесты | расписание выключения |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | из чего складывается счёт, модели оплаты, бюджеты |
| [2. Продвинутая теория](advanced.ru.md) | распределение затрат, оптимизация, FinOps |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 15-cost-management level 5` |
| 6. Тесты | пока не создан — `/learn cloud 15-cost-management level 6` |

## Связанные материалы

- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [12 · Наблюдаемость](../../modules/12-observability/overview.ru.md)
- [Requests и limits в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Облака: управление и стандарты](../16-governance/overview.ru.md)

---
title: "05 · Сети"
lang: ru
track: cloud
kind: module
doc: overview
slug: 05-networking
part: 1
levels: [1, 2, 3, 4]
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-04
---

# 05 · Сети

🌐 **Русский** · [English](overview.en.md)

> Виртуальная сеть (VNet) — это ваша изолированная частная сеть в регионе Azure: адреса, подсети, правила фильтрации и пути к сервисам.

## Коротко

Проектирование начинается с адресного плана: его трудно менять потом. Расчёты адресов и модель правил выполнены на .NET 11; поведение самой сети Azure описано по документации.

## Ключевые идеи

- VNet живёт в одном регионе и охватывает его зоны.
- В каждой подсети Azure занимает пять адресов.
- NSG: меньший номер приоритета важнее, первое совпадение решает.
- Пиринг не транзитивен, пересекающиеся адреса соединить нельзя.
- Private endpoint не закрывает публичный доступ сам.

## Минимальный пример

```console
$ az network vnet create -g learn -n main --address-prefix 10.10.0.0/16 --subnet-name web --subnet-prefix 10.10.1.0/24
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Фильтровать трафик подсети | network security group |
| Приватный доступ к PaaS | private endpoint |
| Соединить две VNet | peering |
| Связать с офисом | VPN Gateway или ExpressRoute |
| HTTP-балансировка по всему миру | Front Door |
| Исходящий доступ в интернет | NAT gateway |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | VNet, подсети, адреса, NSG |
| [2. Продвинутая теория](advanced.ru.md) | приватный доступ, пиринг, балансировщики, исходящий трафик |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 05-networking level 5` |
| 6. Тесты | пока не создан — `/learn cloud 05-networking level 6` |

## Связанные материалы

- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Сеть в Linux](../../../linux/modules/10-networking/overview.ru.md)
- [Services в Kubernetes](../../../kubernetes/modules/06-services/overview.ru.md)
- [YARP](../../../system-design/libraries/yarp/overview.ru.md)
- [Облака: базы данных](../06-databases/overview.ru.md)
- [Облака: безопасность](../14-security/overview.ru.md)

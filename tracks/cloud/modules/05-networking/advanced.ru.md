---
title: "05 · Сети: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 05 · Сети: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Пиринг и гибридные соединения

- Peering соединяет VNet напрямую, в том числе из разных регионов и подписок.
- Он **не транзитивен**: если A связана с B, а B с C, A не видит C. Для «звезды» (hub-and-spoke) нужна маршрутизация через сетевое устройство или шлюз в центре.
- Пересекающиеся адресные пространства связать нельзя.
- С локальной сетью связывают VPN Gateway (через интернет, шифрованно) или ExpressRoute (выделенный канал).

## Приватный доступ к PaaS

| | Service endpoint | Private endpoint |
|---|---|---|
| Что это | прямой маршрут из подсети к сервису по магистрали Azure | сетевой интерфейс с приватным IP в вашей VNet |
| Адрес сервиса | остаётся публичным | становится приватным |
| DNS | не меняется | нужна настройка, обычно private DNS zone |
| Из локальной сети | не работает | работает через VPN или ExpressRoute |

Microsoft рекомендует private endpoint. Две частые ошибки: забытая DNS-зона (имя по-прежнему разрешается в публичный адрес) и оставленный открытым публичный доступ — private endpoint сам его не отключает.

## Балансировщики

| Сервис | Уровень | Охват | Для чего |
|---|---|---|---|
| Load Balancer | L4 (TCP, UDP) | регион или глобально | быстрое распределение соединений |
| Application Gateway | L7 | регион | HTTP-маршрутизация, TLS, WAF |
| Front Door | L7 | глобально | вход с краёв сети, кэш, переключение между регионами |
| Traffic Manager | DNS | глобально | выбор региона по DNS |

Traffic Manager не пропускает трафик через себя: он отвечает на DNS-запрос, поэтому переключение зависит от кэширования DNS и медленнее, чем у Front Door.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы облаков и Azure](../../modules/01-cloud-fundamentals/overview.ru.md)
- [Масштабирование и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Сеть в Linux](../../../linux/modules/10-networking/overview.ru.md)
- [Services в Kubernetes](../../../kubernetes/modules/06-services/overview.ru.md)
- [YARP](../../../system-design/libraries/yarp/overview.ru.md)

## Источники

- [Virtual network FAQ](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-networks-faq)
- [Network security groups](https://learn.microsoft.com/en-us/azure/virtual-network/network-security-groups-overview)
- [Virtual network peering](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-peering-overview)
- [Private endpoints](https://learn.microsoft.com/en-us/azure/private-link/private-endpoint-overview)
- [Service endpoints](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-service-endpoints-overview)
- [Load balancing options](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/load-balancing-overview)
- [Default outbound access](https://learn.microsoft.com/en-us/azure/virtual-network/ip-services/default-outbound-access)

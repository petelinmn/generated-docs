---
title: "05 · Сети: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 05 · Сети: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Исходящий доступ в интернет

Раньше машина без публичного адреса всё равно выходила в интернет через неявный адрес Microsoft, который мог меняться без предупреждения. Для новых виртуальных сетей, создаваемых версиями API после 31 марта 2026 года, подсети по умолчанию приватные (`defaultOutboundAccess` = false). Задавайте исходящий путь явно: NAT gateway, исходящие правила балансировщика или публичный IP. NAT gateway даёт постоянные адреса, которые партнёры могут внести в свои списки разрешений.

> ⚠️ Проверить: 

## Диагностика связности

1. Во что разрешается имя: публичный или приватный адрес?
2. Есть ли маршрут (пиринг, таблица маршрутов, шлюз)?
3. Какое правило NSG срабатывает на подсети и на интерфейсе? Network Watcher умеет это проверять.
4. Не блокирует ли файрвол самого сервиса или приложения?
5. Слушает ли приложение нужный порт и адрес?

> ⚠️ Проверить: 

## Проектные решения и соответствия

- Отдельные подсети для веба, приложения и данных с NSG между ними.
- Наружу смотрит только точка входа; базы и очереди — приватные.
- Адресный план один на всю организацию.
- Сеть — не единственная защита: идентичность и права нужны всё равно.

| Azure | AWS | Google Cloud |
|---|---|---|
| Virtual Network | VPC | VPC |
| NSG | security groups | firewall rules |
| Load Balancer | Network Load Balancer | Network Load Balancing |
| Application Gateway | Application Load Balancer | Cloud Load Balancing |
| Front Door | CloudFront, Global Accelerator | Cloud CDN, Cloud Load Balancing |
| Azure DNS | Route 53 | Cloud DNS |

Важное отличие: VPC в Google Cloud глобальна, а VNet и AWS VPC — региональные.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Сколько свободных адресов в `/24`?</summary>

251\.

→ [основы](basics.ru.md#vnet-и-адресный-план)

</details>

<details><summary>2. Может ли VNet охватывать два региона?</summary>

Нет.

→ [основы](basics.ru.md#vnet-и-адресный-план)

</details>

<details><summary>3. Какое правило победит: 100 allow или 200 deny?</summary>

100\.

→ [основы](basics.ru.md#network-security-group)

</details>

<details><summary>4. Что значит stateful?</summary>

Ответный трафик разрешён автоматически.

→ [основы](basics.ru.md#stateful-и-два-уровня-фильтрации)

</details>

<details><summary>5. Транзитивен ли пиринг?</summary>

Нет.

→ [продвинутая](advanced.ru.md#пиринг-и-гибридные-соединения)

</details>

<details><summary>6. Чем private endpoint отличается от service endpoint?</summary>

Даёт приватный IP в вашей сети.

→ [продвинутая](advanced.ru.md#приватный-доступ-к-paas)

</details>

<details><summary>7. Почему приложение ходит по публичному адресу после создания private endpoint?</summary>

Не настроен DNS.

→ [продвинутая](advanced.ru.md#приватный-доступ-к-paas)

</details>

<details><summary>8. Когда Front Door, а когда Application Gateway?</summary>

Глобальный вход или региональный.

→ [продвинутая](advanced.ru.md#балансировщики)

</details>

<details><summary>9. Зачем NAT gateway?</summary>

Явный исходящий путь с постоянными адресами.

→ [эксперт](expert.ru.md#исходящий-доступ-в-интернет)

</details>

<details><summary>10. С чего начать диагностику?</summary>

С разрешения имени.

→ [эксперт](expert.ru.md#диагностика-связности)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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

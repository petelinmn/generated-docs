---
title: "05 · Сети: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 05 · Сети: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Адреса, подсети и фильтрация.

## VNet и адресный план

```csharp
var vnet = IPNetwork.Parse("10.10.0.0/16");
var web = IPNetwork.Parse("10.10.1.0/24");
var tiny = IPNetwork.Parse("10.10.2.0/29");

foreach (var subnet in new[] { web, tiny })
{
    var total = 1 << (32 - subnet.PrefixLength);
    Console.WriteLine($"{subnet}: {total} addresses, {total - 5} usable in Azure");
}
Console.WriteLine($"web inside vnet: {vnet.Contains(web.BaseAddress)}");
Console.WriteLine($"10.11.0.5 inside vnet: {vnet.Contains(IPAddress.Parse("10.11.0.5"))}");
```

```text
10.10.1.0/24: 256 addresses, 251 usable in Azure
10.10.2.0/29: 8 addresses, 3 usable in Azure
web inside vnet: True
10.11.0.5 inside vnet: False
```

- Из каждой подсети Azure занимает первые четыре адреса и последний, поэтому в `/29` остаётся всего три. Меньше `/29` подсеть не бывает.
- Используйте частные диапазоны, не пересекающиеся с офисом и другими VNet: иначе их не связать.
- Некоторым сервисам нужна выделенная подсеть определённого размера — оставляйте запас.

## Network security group

NSG — список правил для подсети или сетевого интерфейса. Приоритет задаётся числом:

```console
$ az network nsg rule create --help
    --priority          [Required] : Priority of the rule. The value can be between 100 and 4096.
```

Правила по умолчанию (их нельзя удалить, но можно перекрыть правилом с меньшим числом):

| Приоритет | Входящие | Исходящие |
|---|---|---|
| 65000 | `AllowVNetInBound` | `AllowVnetOutBound` |
| 65001 | `AllowAzureLoadBalancerInBound` | `AllowInternetOutBound` |
| 65500 | `DenyAllInbound` | `DenyAllOutBound` |

Модель вычисления:

```csharp
List<Rule> inbound =
[
    new(100, "allow-https", "*", 443, true),
    new(200, "deny-bad-range", "203.0.113.0/24", null, false),
    new(65000, "AllowVNetInBound", "10.10.0.0/16", null, true), // simplified: VirtualNetwork tag
    new(65500, "DenyAllInbound", "*", null, false),
];

Console.WriteLine(Decide(inbound, "198.51.100.7", 443));
Console.WriteLine(Decide(inbound, "203.0.113.9", 443));
Console.WriteLine(Decide(inbound, "203.0.113.9", 22));
Console.WriteLine(Decide(inbound, "10.10.1.4", 5432));
Console.WriteLine(Decide(inbound, "198.51.100.7", 22));

static string Decide(IEnumerable<Rule> rules, string source, int port)
{
    var address = IPAddress.Parse(source);
    var rule = rules.OrderBy(r => r.Priority).First(r =>
        (r.Source == "*" || IPNetwork.Parse(r.Source).Contains(address)) && (r.Port is null || r.Port == port));
    return $"{(rule.Allow ? "allow" : "deny"),-5} by {rule.Name}";
}

record Rule(int Priority, string Name, string Source, int? Port, bool Allow);
```

```text
allow by allow-https
allow by allow-https
deny  by deny-bad-range
allow by AllowVNetInBound
deny  by DenyAllInbound
```

Второе обращение прошло, хотя диапазон «запрещён»: разрешающее правило 100 сработало раньше запрещающего 200.

## Stateful и два уровня фильтрации

NSG отслеживает соединения (stateful): ответ на разрешённое входящее соединение пропускается без отдельного исходящего правила. Если NSG есть и на подсети, и на интерфейсе, входящий трафик проходит сначала подсеть, потом интерфейс, исходящий — наоборот; разрешить должны оба.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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

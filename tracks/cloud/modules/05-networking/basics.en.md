---
title: "05 · Networking: basics"
lang: en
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

# 05 · Networking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Addresses, subnets and filtering.

## VNets and the address plan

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

- Azure takes the first four addresses and the last of every subnet, so a `/29` leaves only three. A subnet cannot be smaller than `/29`.
- Use private ranges that do not overlap with the office or other VNets: otherwise you cannot connect them.
- Some services need a dedicated subnet of a certain size — leave room.

## Network security groups

An NSG is a list of rules for a subnet or a network interface. Priority is a number:

```console
$ az network nsg rule create --help
    --priority          [Required] : Priority of the rule. The value can be between 100 and 4096.
```

Default rules (they cannot be deleted, only overridden by a lower number):

| Priority | Inbound | Outbound |
|---|---|---|
| 65000 | `AllowVNetInBound` | `AllowVnetOutBound` |
| 65001 | `AllowAzureLoadBalancerInBound` | `AllowInternetOutBound` |
| 65500 | `DenyAllInbound` | `DenyAllOutBound` |

An evaluation model:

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

The second request passed although the range is "denied": the allow rule 100 matched before the deny rule 200.

## Statefulness and two filtering levels

An NSG tracks connections (stateful): the reply to an allowed inbound connection passes without an outbound rule. With NSGs on both the subnet and the interface, inbound traffic passes the subnet first, then the interface, outbound the other way round; both must allow.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Linux networking](../../../linux/modules/10-networking/overview.en.md)
- [Kubernetes Services](../../../kubernetes/modules/06-services/overview.en.md)
- [YARP](../../../system-design/libraries/yarp/overview.en.md)

## Sources

- [Virtual network FAQ](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-networks-faq)
- [Network security groups](https://learn.microsoft.com/en-us/azure/virtual-network/network-security-groups-overview)
- [Virtual network peering](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-peering-overview)
- [Private endpoints](https://learn.microsoft.com/en-us/azure/private-link/private-endpoint-overview)
- [Service endpoints](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-service-endpoints-overview)
- [Load balancing options](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/load-balancing-overview)
- [Default outbound access](https://learn.microsoft.com/en-us/azure/virtual-network/ip-services/default-outbound-access)

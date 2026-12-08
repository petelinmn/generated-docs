---
title: "05 · Networking: advanced"
lang: en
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

# 05 · Networking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Connecting networks, private access and load balancing.

## Peering and hybrid connections

- Peering connects VNets directly, also across regions and subscriptions.
- It is **not transitive**: if A peers with B and B with C, A does not see C. A hub-and-spoke layout needs routing through an appliance or gateway in the hub.
- Overlapping address spaces cannot be peered.
- An on-premises network is connected by VPN Gateway (over the internet, encrypted) or ExpressRoute (a dedicated circuit).

## Private access to PaaS

| | Service endpoint | Private endpoint |
|---|---|---|
| What it is | a direct route from a subnet to the service over the Azure backbone | a network interface with a private IP in your VNet |
| Service address | stays public | becomes private |
| DNS | unchanged | needs configuration, usually a private DNS zone |
| From on-premises | does not work | works over VPN or ExpressRoute |

Microsoft recommends private endpoints. Two common mistakes: a forgotten DNS zone (the name still resolves to the public address) and public access left open — a private endpoint does not disable it.

## Load balancers

| Service | Layer | Scope | For |
|---|---|---|---|
| Load Balancer | L4 (TCP, UDP) | regional or global | fast connection distribution |
| Application Gateway | L7 | regional | HTTP routing, TLS, WAF |
| Front Door | L7 | global | edge entry, caching, failover between regions |
| Traffic Manager | DNS | global | choosing a region via DNS |

Traffic Manager does not carry traffic: it answers a DNS query, so failover depends on DNS caching and is slower than Front Door's.

## Related materials

- [Expert theory](expert.en.md)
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

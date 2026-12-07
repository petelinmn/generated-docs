---
title: "05 · Networking"
lang: en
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

# 05 · Networking

🌐 [Русский](overview.ru.md) · **English**

> A virtual network (VNet) is your isolated private network in an Azure region: addresses, subnets, filtering rules and paths to services.

## In short

Design starts with the address plan: it is hard to change later. Address arithmetic and the rule model ran on .NET 11; the behaviour of the Azure network itself follows the documentation.

## Key ideas

- A VNet lives in one region and spans its zones.
- Azure reserves five addresses in every subnet.
- NSG: a lower priority number wins, the first match decides.
- Peering is not transitive; overlapping address spaces cannot be peered.
- A private endpoint does not close public access by itself.

## Minimal example

```console
$ az network vnet create -g learn -n main --address-prefix 10.10.0.0/16 --subnet-name web --subnet-prefix 10.10.1.0/24
```

## When to use and when not

| Task | Tool |
|---|---|
| Filter a subnet's traffic | network security group |
| Private access to PaaS | private endpoint |
| Connect two VNets | peering |
| Connect an office | VPN Gateway or ExpressRoute |
| Worldwide HTTP balancing | Front Door |
| Outbound internet access | NAT gateway |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | VNet, subnets, addresses, NSG |
| [2. Advanced theory](advanced.en.md) | private access, peering, load balancers, outbound traffic |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 05-networking level 5` |
| 6. Tests | not created yet — `/learn cloud 05-networking level 6` |

## Related materials

- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Linux networking](../../../linux/modules/10-networking/overview.en.md)
- [Kubernetes Services](../../../kubernetes/modules/06-services/overview.en.md)
- [YARP](../../../system-design/libraries/yarp/overview.en.md)
- [Cloud: databases](../06-databases/overview.en.md)
- [Cloud: security](../14-security/overview.en.md)

---
title: "IP, subnets and routing"
lang: en
track: networks
kind: module
doc: overview
slug: 02-ip-and-routing
part: 1
levels: [1, 2, 3, 4]
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# IP, subnets and routing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**IP** (Internet Protocol) addresses machines and delivers packets across many networks without guarantees: a packet may be lost, delayed or arrive out of order. An address splits into a **network** part and a **host** part; the boundary is set by a prefix (**CIDR**, for example `/24`). Each router looks into a routing table and forwards the packet to the next hop.

## Key ideas

- An **IPv4** address is 32 bits, **IPv6** is 128 bits. The notation `192.168.10.0/24` is a network address with a 24-bit prefix.
- Hosts of one network talk directly (by MAC via **ARP**); all other traffic goes to the default gateway.
- A router picks the route with the **longest matching prefix**.
- Private ranges (`10/8`, `172.16/12`, `192.168/16`) are not routed on the internet; **NAT** rewrites the address and port at the border.
- **TTL** is decreased at every router and keeps a packet from looping; `traceroute` relies on it.
- **ICMP** reports errors and powers `ping`.
- Between provider networks routes are exchanged by **BGP**; inside a network, by OSPF and similar protocols.

## Minimal example

```python
import ipaddress

net = ipaddress.ip_network("192.168.10.0/24")
print(net.network_address, net.broadcast_address, net.netmask, net.num_addresses)
print(len(list(net.hosts())), next(net.hosts()))
print(ipaddress.ip_address("192.168.10.77") in net, ipaddress.ip_address("192.168.11.1") in net)
```

```text
192.168.10.0 192.168.10.255 255.255.255.0 256
254 192.168.10.1
True False
```

## When to use and when not

- ✅ Planning addresses and subnets, working out "why doesn't it ping", reading routing tables.
- ❌ IP guarantees neither delivery nor order: reliability comes from the transport layer ([TCP and UDP](../03-tcp-and-udp/overview.en.md)).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | addresses, CIDR, subnets, routing table, ARP, ICMP, TTL |
| [2. Advanced](advanced.en.md) | subnet planning, IPv6, NAT, fragmentation and PMTUD, routing protocols |
| [3. Expert](expert.en.md) | range reference, ARP and ICMP formats, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 02-ip-and-routing level 5` |
| 6. Tests | not generated yet — `/learn networks 02-ip-and-routing level 6` |

## Related materials

- Prerequisite: [Layers and models](../01-layers-and-model/overview.en.md)
- Next: [TCP and UDP](../03-tcp-and-udp/overview.en.md); [troubleshooting and network security](../12-troubleshooting-and-security/overview.en.md)
- In other tracks: [Linux](../../../linux/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md) (cluster networking), [system design](../../../system-design/overview.en.md)

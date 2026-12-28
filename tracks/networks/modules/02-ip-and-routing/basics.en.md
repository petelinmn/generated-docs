---
title: "IP, subnets and routing: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-28
---

# IP, subnets and routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Layers and models](../01-layers-and-model/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 01](../01-layers-and-model/basics.en.md) showed that an IP address belongs to the network layer. Here the structure of addresses, subnets and the routing table is studied. By the end of the module the reader can:

- read an address with a prefix (`/24`) and compute the network, the broadcast address and the number of hosts;
- split a pool into subnets of given sizes;
- predict a route by the longest prefix rule;
- explain the roles of ARP, ICMP and TTL.

## The model: postal codes

An IP address is built like an address with a code: the high part (the **prefix**) is the network number, the low part is the host number in it. The notation `192.168.10.77/24` says: the first 24 bits are the network, the remaining 8 the host. A network joins hosts that talk directly (through the link layer); packets between networks are passed by **routers**. Each host has a **routing table**: “for addresses from such a network send to such a next hop”. Several rows may fit, and the **longest prefix** (the most specific) wins. The row `0.0.0.0/0` is the **default route** to the **gateway**. Addresses from private ranges (`10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`) are not routed on the internet.

```mermaid
flowchart LR
  H["host 10.20.0.5"] --> T["routing table<br/>longest prefix"]
  T -->|10.20.0.0/16| L["local network"]
  T -->|10.20.1.0/24| V["VPN to the partner"]
  T -->|0.0.0.0/0| G["gateway to the internet"]
```

## Why it matters

To understand why one server is reachable and another is not, you need to know how an address turns into a route: is it my own segment, where does the rest go, who answers.

## Address and prefix

An IPv4 address is four bytes: `192.168.10.77` is one 32-bit number. The prefix `/24` means "the first 24 bits are the network number, the remaining 8 the host number".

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

A `/24` network has 256 addresses; the first (network address) and the last (broadcast) are not given to hosts, so there are 254 hosts.

## Subnets

One network can be cut into smaller ones by lengthening the prefix, or merged into a larger one by shortening it:

```python
import ipaddress

net = ipaddress.ip_network("10.0.0.0/22")
for s in net.subnets(new_prefix=24):
    print(s)
print(ipaddress.ip_network("10.0.0.0/24").supernet())
iface = ipaddress.ip_interface("172.16.5.130/26")
print(iface.ip, iface.network, iface.network.broadcast_address)
```

```text
10.0.0.0/24
10.0.1.0/24
10.0.2.0/24
10.0.3.0/24
10.0.0.0/23
172.16.5.130 172.16.5.128/26 172.16.5.191
```

The address `172.16.5.130/26` lies in the network `172.16.5.128/26` (64 addresses: .128 to .191).

## Private and special addresses

```python
import ipaddress

print(ipaddress.ip_network("10.0.0.0/8").is_private, ipaddress.ip_address("8.8.8.8").is_private)
print(ipaddress.ip_address("169.254.1.1").is_link_local, ipaddress.ip_address("127.0.0.1").is_loopback)
```

```text
True False
True True
```

Private ranges: `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`. `127.0.0.0/8` is the loopback on the machine itself. `169.254.0.0/16` holds addresses a host assigns itself when it received no configuration.

## The routing table

For each packet a host picks a route from its table. If several match, the longest prefix wins:

```python
import ipaddress

ROUTES = [
    ("0.0.0.0/0", "gateway"),
    ("10.0.0.0/8", "vpn"),
    ("10.1.0.0/16", "office"),
    ("10.1.2.0/24", "lab"),
]

def lookup(dst, routes=ROUTES):
    addr = ipaddress.ip_address(dst)
    best = None
    for prefix, hop in routes:
        net = ipaddress.ip_network(prefix)
        if addr in net and (best is None or net.prefixlen > best[0].prefixlen):
            best = (net, hop)
    return best[1]

for d in ("10.1.2.9", "10.1.9.9", "10.9.9.9", "8.8.8.8"):
    print(d, lookup(d))
```

```text
10.1.2.9 lab
10.1.9.9 office
10.9.9.9 vpn
8.8.8.8 gateway
```

The route `0.0.0.0/0` is the **default route**: it matches everything but is the "shortest", so it is used last. Its next hop is the **default gateway**.

## ARP, ICMP and TTL

- **ARP** (Address Resolution Protocol) finds a neighbour's MAC address from its IP: the host asks everyone on the network "who has 192.168.1.1?" and the owner answers.
- **ICMP** (Internet Control Message Protocol) reports errors ("host unreachable", "time exceeded") and serves `ping` (echo request and echo reply).
- **TTL** (time to live) is a counter in the IP header. Each router decreases it by 1; at zero the packet is dropped and an ICMP "time exceeded" goes back to the sender. `traceroute` relies on this: it sends packets with TTL 1, 2, 3… and learns the path from the replies.

```mermaid
sequenceDiagram
    participant S as Sender
    participant R1 as r1
    participant R2 as r2
    participant R3 as r3
    participant D as Destination
    S->>R1: TTL=1
    R1-->>S: ICMP "time exceeded" from r1
    S->>R2: TTL=2 (via r1)
    R2-->>S: ICMP "time exceeded" from r2
    S->>R3: TTL=3 (via r1, r2)
    R3-->>S: ICMP "time exceeded" from r3
    S->>D: TTL=4 (via r1, r2, r3)
    D-->>S: reply from the destination
```

## Beginner mistakes

- ❌ Counting `/24` as "256 hosts" → ✅ 254: the network and broadcast addresses are taken.
- ❌ Thinking IP guarantees delivery → ✅ a packet may vanish; reliability is TCP's job.
- ❌ Mixing up a network address and a host address: `10.0.0.1/24` as a network is an error → ✅ a network address has zero host bits.

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`ipaddress`, `math`). Run: `python app.py`.

## A scenario: an address plan for a company and a partner connection

The company has been allocated the pool `10.20.0.0/16`. It must be split into subnets for web servers (500 hosts), applications (200), databases (60) and management (20) so that each subnet fits the required number of hosts and does not waste the pool. Then a partner with the network `10.20.1.0/24` is connected to the company over a VPN; the address overlap and the destination of the traffic by the routing table are checked.

`app.py`:

```python
import ipaddress
import math

POOL = ipaddress.ip_network("10.20.0.0/16")
NEEDS = {"web": 500, "app": 200, "db": 60, "mgmt": 20}

def plan(pool, needs):
    """VLSM: largest subnet first, each aligned on its own size."""
    result, cursor = {}, int(pool.network_address)
    for name, hosts in sorted(needs.items(), key=lambda kv: -kv[1]):
        prefix = 32 - math.ceil(math.log2(hosts + 2))     # +2: network and broadcast
        net = ipaddress.ip_network((cursor, prefix))
        result[name] = net
        cursor = int(net.broadcast_address) + 1
    return result

subnets = plan(POOL, NEEDS)
for name, net in subnets.items():
    print(f"{name:5} {str(net):16} usable hosts {net.num_addresses - 2:4} (needed {NEEDS[name]})")

used = sum(n.num_addresses for n in subnets.values())
print("pool used:", f"{used / POOL.num_addresses:.1%}")

# a partner network arrives over a VPN
partner = ipaddress.ip_network("10.20.1.0/24")
clash = [name for name, net in subnets.items() if net.overlaps(partner)]
print("partner", partner, "overlaps with:", clash)

# routing: the longest prefix wins, even when it is a mistake
ROUTES = [("0.0.0.0/0", "internet"), ("10.20.0.0/16", "local"), (str(partner), "vpn")]

def lookup(dst, routes):
    addr = ipaddress.ip_address(dst)
    best = max((ipaddress.ip_network(p) for p, _ in routes if addr in ipaddress.ip_network(p)),
               key=lambda n: n.prefixlen)
    return dict(routes)[str(best)]

web_hosts = ["10.20.0.5", "10.20.1.5"]           # both inside the web subnet 10.20.0.0/23
for h in web_hosts:
    print("web host", h, "->", lookup(h, ROUTES))
print("8.8.8.8 ->", lookup("8.8.8.8", ROUTES))

# the fix: choose a pool that does not clash with the partner
fixed = plan(ipaddress.ip_network("10.30.0.0/16"), NEEDS)
print("clash after moving the pool:", any(n.overlaps(partner) for n in fixed.values()))
```

```text
web   10.20.0.0/23     usable hosts  510 (needed 500)
app   10.20.2.0/24     usable hosts  254 (needed 200)
db    10.20.3.0/26     usable hosts   62 (needed 60)
mgmt  10.20.3.64/27    usable hosts   30 (needed 20)
pool used: 1.3%
partner 10.20.1.0/24 overlaps with: ['web']
web host 10.20.0.5 -> local
web host 10.20.1.5 -> vpn
8.8.8.8 -> internet
clash after moving the pool: False
```

### Walkthrough

- The size of a subnet is the smallest power of two that fits the hosts and two service addresses: for 500 hosts it is 512 addresses, `/23` (510 usable); for 200 — `/24`; for 60 — `/26` (62 usable); for 20 — `/27`. Subnets are allocated from the largest to the smallest and aligned to their own size (the network address is divisible by the block size), so there are no gaps between them. 1.3% of the pool is used: the reserve for growth is huge.
- The partner network `10.20.1.0/24` overlaps with the `web` subnet (`10.20.0.0/23` includes the addresses `10.20.0.0–10.20.1.255`). This is not a configuration mistake of one side but an address conflict: both consider these addresses their own.
- By the routing table `10.20.0.5` goes `local` and `10.20.1.5` goes to `vpn`, though both hosts are in the `web` subnet: the longest prefix wins (`/24` against `/16`). Part of the own servers becomes unreachable from inside, and requests to them go to the partner. The address `8.8.8.8` goes by the default route (`internet`).
- The fix is another pool without overlap (`10.30.0.0/16`): `clash after moving the pool: False`. Subnets are planned so that they do not overlap with the networks to be connected (VPNs, partners, clouds): address translation (NAT) solves the problem partly and complicates diagnostics.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| splitting a network by purpose (web, DB, management) | subnets of different sizes (VLSM) | one flat network |
| internal company addresses | private ranges of RFC 1918 | public addresses without need |
| connecting partners, VPNs, clouds | non-overlapping pools, a plan in advance | overlapping networks + NAT |
| reaching a neighbour in the network | ARP by MAC | a router |
| finding where a path breaks | `traceroute` (TTL) and `ping` (ICMP) | restarting everything |
| names instead of addresses | [DNS](../04-dns/overview.en.md) | addresses in code |

Comparison with analogues: IPv4 gives 32 bits (about 4.3 billion addresses), IPv6 128 bits and removes the need for NAT, but the principles of prefix and routes are the same. Subnets of different sizes save addresses but complicate the plan; equal ones (for example `/24` everywhere) are simpler but waste the pool. Static routes suit small networks, dynamic protocols (BGP, OSPF) — large ones. Addressing inside a cluster and containers is covered in [Kubernetes](../../../kubernetes/overview.en.md) and [Docker](../../../docker/overview.en.md).

## Try it yourself

1. Add a subnet `analytics` for 1000 hosts to `NEEDS`. What happens to the plan?
2. Change the need of `db` to 63 hosts. Which prefix results?
3. Add the route `("10.20.1.0/25", "dmz")`. Where does `10.20.1.5` go?

<details>
<summary>Answers</summary>

1. `analytics` gets `10.20.0.0/22` (1022 usable), the others shift: `web` — `10.20.4.0/23`, `app` — `10.20.6.0/24`, `db` — `10.20.7.0/26`, `mgmt` — `10.20.7.64/27`. Now the partner `10.20.1.0/24` overlaps with `analytics`: the order of allocation changes who conflicts.
2. `/25` (126 usable): 63 + 2 = 65 addresses do not fit in 64, 128 are needed. The power-of-two boundary gives a jump in the size of a subnet.
3. To `dmz`: the prefix `/25` is longer than `/24`, so the more specific route wins. Such “holes” in large routes are convenient for exceptions but are easy to create by mistake.

</details>

## Summary

- An address with a prefix is split into network and host; `/24` gives 254 hosts (two addresses are service ones).
- Subnets are allocated from the largest to the smallest and aligned to their size.
- A route is chosen by the longest fitting prefix; `0.0.0.0/0` is the default route.
- Overlapping networks break routing: they are checked before connecting.
- ARP finds the MAC of a neighbour, ICMP reports errors, TTL protects from loops and underlies `traceroute`.

**Next:** how data is delivered reliably over unreliable IP is in [module 03](../03-tcp-and-udp/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- Next: [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 791: Internet Protocol](https://www.rfc-editor.org/rfc/rfc791)
- [RFC 4632: CIDR](https://www.rfc-editor.org/rfc/rfc4632)
- [RFC 1918: Address Allocation for Private Internets](https://www.rfc-editor.org/rfc/rfc1918)
- [RFC 826: ARP](https://www.rfc-editor.org/rfc/rfc826)
- [RFC 792: ICMP](https://www.rfc-editor.org/rfc/rfc792)
- [Python: the ipaddress module](https://docs.python.org/3/library/ipaddress.html)

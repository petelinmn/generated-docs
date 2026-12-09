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
updated: 2026-12-09
---

# IP, subnets and routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Layers and models](../01-layers-and-model/overview.en.md) · **Time:** ~1.5 h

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

```python
route = ["r1", "r2", "r3", "dest"]

def send(ttl):
    for hop in route:
        ttl -= 1
        if hop == "dest":
            return "reply from dest"
        if ttl == 0:
            return f"time exceeded from {hop}"

for ttl in (1, 2, 3, 4):
    print(ttl, send(ttl))
```

```text
1 time exceeded from r1
2 time exceeded from r2
3 time exceeded from r3
4 reply from dest
```

## Beginner mistakes

- ❌ Counting `/24` as "256 hosts" → ✅ 254: the network and broadcast addresses are taken.
- ❌ Thinking IP guarantees delivery → ✅ a packet may vanish; reliability is TCP's job.
- ❌ Mixing up a network address and a host address: `10.0.0.1/24` as a network is an error → ✅ a network address has zero host bits.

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

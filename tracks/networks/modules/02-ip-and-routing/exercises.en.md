---
title: "Exercises: IP, subnets and routing"
lang: en
track: networks
kind: module
doc: exercises
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: IP, subnets and routing

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Network and hosts from an address

**Task:** for the interface `192.168.5.200/27` find the network and the number of host addresses.

**Expected result:**

```text
192.168.5.192/27 30
```

<details><summary>Hint</summary>

`ipaddress.ip_interface` provides a `network` property; there are two fewer hosts than addresses.

</details>

<details><summary>Solution</summary>

```python
import ipaddress

iface = ipaddress.ip_interface("192.168.5.200/27")
print(iface.network, iface.network.num_addresses - 2)
```

```text
192.168.5.192/27 30
```

`/27` is 32 addresses in blocks of 32: 200 falls into the block starting at 192.

</details>

## 2. 🟡 Allocate subnets

**Task:** from the block `10.0.0.0/24` carve out subnets for 10, 100 and 50 hosts. Allocate from largest to smallest so the boundaries stay aligned.

**Expected result:**

```text
100 10.0.0.0/25
50 10.0.0.128/26
10 10.0.0.192/28
```

<details><summary>Hint</summary>

The prefix is `32 − ⌈log₂(h + 2)⌉`. The next subnet starts right after the broadcast address of the previous one.

</details>

<details><summary>Solution</summary>

```python
import ipaddress
import math


def vlsm(block, host_counts):
    """Allocate subnets for the given host counts, largest first, from one block."""
    free = ipaddress.ip_network(block)
    result = {}
    cursor = int(free.network_address)
    for hosts in sorted(host_counts, reverse=True):
        prefix = 32 - math.ceil(math.log2(hosts + 2))
        net = ipaddress.ip_network((cursor, prefix))
        result[hosts] = net
        cursor = int(net.broadcast_address) + 1
    return result


for hosts, net in vlsm("10.0.0.0/24", [10, 100, 50]).items():
    print(hosts, net)
```

```text
100 10.0.0.0/25
50 10.0.0.128/26
10 10.0.0.192/28
```

Largest subnets first: each next one starts on a boundary that is a multiple of its size.

</details>

## 3. 🔴 A routing table on a prefix tree

**Task:** implement `TrieRouter` with the methods `add(prefix, hop)` and `lookup(dst)` that finds the longest matching prefix by walking the address bits rather than scanning all routes.

**Expected result:**

```text
10.1.2.9 lab
10.1.9.9 office
10.9.9.9 vpn
8.8.8.8 gateway
```

<details><summary>Hint</summary>

Each address bit is a step down the tree (`"0"` or `"1"`). At the node where a prefix ends, store its next hop. While looking up, remember the last one you met.

</details>

<details><summary>Solution</summary>

```python
import ipaddress


class TrieRouter:
    """Longest-prefix match on a binary trie of address bits."""

    def __init__(self):
        self.root = {}

    def add(self, prefix, hop):
        net = ipaddress.ip_network(prefix)
        bits = format(int(net.network_address), "032b")[:net.prefixlen]
        node = self.root
        for b in bits:
            node = node.setdefault(b, {})
        node["hop"] = hop

    def lookup(self, dst):
        bits = format(int(ipaddress.ip_address(dst)), "032b")
        node, best = self.root, self.root.get("hop")
        for b in bits:
            node = node.get(b)
            if node is None:
                break
            best = node.get("hop", best)
        return best


r = TrieRouter()
for p, h in [("0.0.0.0/0", "gateway"), ("10.0.0.0/8", "vpn"), ("10.1.0.0/16", "office"), ("10.1.2.0/24", "lab")]:
    r.add(p, h)
for d in ("10.1.2.9", "10.1.9.9", "10.9.9.9", "8.8.8.8"):
    print(d, r.lookup(d))
```

```text
10.1.2.9 lab
10.1.9.9 office
10.9.9.9 vpn
8.8.8.8 gateway
```

The lookup takes at most 32 steps regardless of the number of routes — real routers' tables work this way (in a simplified form).

</details>

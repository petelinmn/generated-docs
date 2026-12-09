---
title: "IP, subnets and routing: advanced"
lang: en
track: networks
kind: module
doc: advanced
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# IP, subnets and routing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Subnet planning

A network is divided by the number of hosts. For `h` hosts the prefix is `32 − ⌈log₂(h + 2)⌉` (two addresses go to the network and broadcast). If subnets of different sizes are needed (**VLSM**, variable-length subnet masks), allocate the largest first: that keeps boundaries aligned.

```python
import ipaddress
import math

nets = [ipaddress.ip_network(x) for x in ("192.168.0.0/24", "192.168.1.0/24", "192.168.2.0/24", "192.168.3.0/24")]
print(list(ipaddress.collapse_addresses(nets)))
print([32 - math.ceil(math.log2(h + 2)) for h in (100, 50, 10)])
print(ipaddress.ip_network("10.0.0.0/24").overlaps(ipaddress.ip_network("10.0.0.128/25")))
```

```text
[IPv4Network('192.168.0.0/22')]
[25, 26, 28]
True
```

Four adjacent `/24` networks collapse into one `/22` (**route summarization**): this keeps routing tables short. Overlapping ranges (`overlaps`) are a common cause of trouble when merging networks and VPNs.

## IPv6

IPv6 uses 128 bits. The notation is shortened: leading zeros in groups are dropped, and one run of zero groups is replaced by `::`.

```python
import ipaddress

a = ipaddress.ip_address("2001:db8::1")
print(a.exploded, a.version)
print(ipaddress.ip_network("2001:db8:abcd:12::/64").num_addresses)
print(ipaddress.ip_address("::ffff:192.0.2.1").ipv4_mapped)
```

```text
2001:0db8:0000:0000:0000:0000:0000:0001 6
18446744073709551616
192.0.2.1
```

- The standard subnet is `/64`: 2⁶⁴ addresses per segment, so address exhaustion is not a concern.
- There is no broadcast: multicast is used instead.
- Instead of ARP there is **NDP** (Neighbor Discovery Protocol) over ICMPv6.
- A host usually has several addresses: link-local (`fe80::/10`) and global.
- An address like `::ffff:192.0.2.1` is an IPv4 address mapped into IPv6 (this is how programs with an IPv6 socket see IPv4 clients).

Detailed ranges are in the [expert theory](expert.en.md).

## NAT

**NAT** (network address translation) rewrites the address and port of packets at the network border. The most common form is **PAT** (port address translation, also masquerade): many private addresses share one public address and differ by port.

```python
class Nat:
    """Source NAT: maps (private ip, port) to (public ip, public port)."""
    def __init__(self, public_ip, first_port=40000):
        self.public_ip, self.next_port = public_ip, first_port
        self.out, self.back = {}, {}

    def outbound(self, src_ip, src_port):
        key = (src_ip, src_port)
        if key not in self.out:
            self.out[key] = (self.public_ip, self.next_port)
            self.back[self.next_port] = key
            self.next_port += 1
        return self.out[key]

    def inbound(self, dst_port):
        return self.back.get(dst_port)       # None: no mapping, packet is dropped

nat = Nat("203.0.113.5")
print(nat.outbound("192.168.1.10", 51000))
print(nat.outbound("192.168.1.11", 51000))
print(nat.outbound("192.168.1.10", 51000))
print(nat.inbound(40001), nat.inbound(45555))
```

```text
('203.0.113.5', 40000)
('203.0.113.5', 40001)
('203.0.113.5', 40000)
('192.168.1.11', 51000) None
```

The identical ports of two machines (51000) got different external ports. An inbound packet without a table entry is dropped — which is why you cannot simply connect from the internet to a machine behind NAT (port forwarding or NAT traversal is needed). NAT breaks end-to-end addressing; IPv6 was designed so that NAT is not required.

## Fragmentation and PMTUD

If a packet does not fit into the link MTU, IPv4 may fragment it. The data size in a fragment (except the last) is a multiple of 8 bytes. For 4000 bytes of data at an MTU of 1500:

```python
payload, mtu = 4000, 1500
per = (mtu - 20) // 8 * 8          # data per fragment, multiple of 8
off, frags = 0, []
while off < payload:
    n = min(per, payload - off)
    frags.append((off, n, off + n < payload))   # (offset, size, more fragments)
    off += n
print(per, frags)
```

```text
1480 [(0, 1480, True), (1480, 1480, True), (2960, 1040, False)]
```

Losing one fragment loses the whole packet, and firewalls often block fragments. So **Path MTU Discovery** (PMTUD) is used: the sender sets the DF ("don't fragment") bit, and a router with a smaller MTU returns an ICMP "Fragmentation needed" with the allowed size. If ICMP is filtered, the connection "hangs" on large packets — the classic "ping works but the page does not load". In IPv6 routers never fragment: only the sender does.

## Routing

- **Static routes** are set by an administrator.
- **Dynamic** protocols exchange information: inside an organization (IGP) — **OSPF**, **IS-IS**; between organizations (autonomous systems, AS) — **BGP**.
- BGP exchanges routes to prefixes, choosing a path by policy and by the AS path length.
- A host normally has a table of two or three entries: its own network, the default gateway, loopback.

## Best practices

- Plan addresses with headroom and without overlaps: private ranges of different sites and VPNs must not coincide.
- Do not filter ICMP wholesale: without "Fragmentation needed" PMTUD breaks.
- Design new systems for IPv6; do not count on end-to-end IPv4 addressing.

## Common mistakes

- ❌ Blocking all ICMP "for security" → ✅ allow the types needed for PMTUD and diagnostics.
- ❌ Choosing `192.168.0.0/24` for a VPN, like home networks → ✅ a rarer range from `10.0.0.0/8` or `172.16.0.0/12`.
- ❌ Handing out IPv6 networks smaller than `/64` → ✅ `/64` is the standard for a segment (address autoconfiguration relies on it).

## Comparison with other tracks

- In [Kubernetes](../../../kubernetes/overview.en.md) every pod has its own IP, and the pod and service CIDR ranges must not overlap with external networks.
- In [Linux](../../../linux/overview.en.md) the routing table is shown with `ip route` and neighbours with `ip neigh`.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Layers and models](../01-layers-and-model/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 8200: IPv6](https://www.rfc-editor.org/rfc/rfc8200)
- [RFC 4861: Neighbor Discovery for IPv6](https://www.rfc-editor.org/rfc/rfc4861)
- [RFC 4271: BGP-4](https://www.rfc-editor.org/rfc/rfc4271)
- [RFC 1191: Path MTU Discovery](https://www.rfc-editor.org/rfc/rfc1191)
- [RFC 3022: Traditional IP NAT](https://www.rfc-editor.org/rfc/rfc3022)

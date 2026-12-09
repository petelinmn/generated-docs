---
title: "IP, subnets and routing: expert"
lang: en
track: networks
kind: module
doc: expert
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# IP, subnets and routing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Forwarding a packet by a router: read the destination address, find the longest matching prefix in the table, decrease the TTL (at zero — drop and send an ICMP "time exceeded"), recompute the header checksum, determine the MAC of the next hop (via ARP or NDP) and send the frame. Tables of large routers are kept in prefix trees and special memory (TCAM) so that lookups are fast.

A host decides the same way, but more simply: if the destination is in my subnet — send directly (learning the MAC via ARP), otherwise — to the default gateway.

```mermaid
flowchart TD
    P[Packet for address X] --> Q{X in my subnet?}
    Q -- yes --> A[ARP: MAC of X] --> S[Send frame to X]
    Q -- no --> G[ARP: MAC of gateway] --> S2[Send frame to gateway]
```

## Reference

### Special IPv4 ranges

| Range | Purpose |
|---|---|
| `0.0.0.0/8` | "this host", `0.0.0.0` — any address |
| `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16` | private networks (RFC 1918) |
| `100.64.0.0/10` | shared space for carrier-grade NAT (CGNAT, RFC 6598) |
| `127.0.0.0/8` | loopback |
| `169.254.0.0/16` | autoconfiguration (link-local) |
| `192.0.2.0/24`, `198.51.100.0/24`, `203.0.113.0/24` | documentation and examples (RFC 5737) |
| `224.0.0.0/4` | multicast |
| `240.0.0.0/4` | reserved |
| `255.255.255.255` | limited broadcast |

### IPv6 address types

| Prefix | Purpose |
|---|---|
| `::1/128` | loopback |
| `::/128` | unspecified address |
| `fe80::/10` | link-local, valid within one link |
| `fc00::/7` | unique local addresses (ULA, like private) |
| `2000::/3` | global addresses |
| `ff00::/8` | multicast |
| `2001:db8::/32` | documentation |

### Main ICMP types (IPv4)

| Type | Meaning |
|---|---|
| 0 | echo reply |
| 3 | destination unreachable (including "fragmentation needed") |
| 5 | redirect |
| 8 | echo request |
| 11 | time exceeded |
| 12 | parameter problem |

### The ICMP echo request packet

Type 8, code 0, checksum (2 bytes), identifier, sequence number, data. The checksum is computed as in [Layers and models](../01-layers-and-model/expert.en.md).

```python
import struct

def checksum(data: bytes) -> int:
    if len(data) % 2:
        data += b"\x00"
    s = sum(int.from_bytes(data[i:i + 2], "big") for i in range(0, len(data), 2))
    while s >> 16:
        s = (s & 0xFFFF) + (s >> 16)
    return ~s & 0xFFFF

def icmp_echo(ident, seq, payload=b"abcd"):
    header = struct.pack("!BBHHH", 8, 0, 0, ident, seq)      # type 8 = echo request
    csum = checksum(header + payload)
    return struct.pack("!BBHHH", 8, 0, csum, ident, seq) + payload

pkt = icmp_echo(0x1234, 1)
print(pkt.hex())
print(checksum(pkt))
```

```text
080021041234000161626364
0
```

### The ARP packet

28 bytes for Ethernet and IPv4: hardware type (1), protocol (`0x0800`), address lengths (6 and 4), operation (1 — request, 2 — reply), sender MAC and IP, target MAC and IP.

```python
import struct

def arp_request(sender_mac, sender_ip, target_ip):
    return struct.pack("!HHBBH6s4s6s4s", 1, 0x0800, 6, 4, 1, sender_mac, sender_ip,
                       b"\x00" * 6, target_ip)

arp = arp_request(bytes.fromhex("112233445566"), bytes([192, 168, 1, 10]), bytes([192, 168, 1, 1]))
print(len(arp), arp.hex())
```

```text
28 0001080006040001112233445566c0a8010a000000000000c0a80101
```

The request goes out as a broadcast (frame to `ff:ff:ff:ff:ff:ff`), the reply is unicast. The result is kept in the host's ARP cache for a limited time.

## Gotchas

### Host bits in a network notation

```python
import ipaddress

try:
    ipaddress.ip_network("10.0.0.1/24")
except ValueError as e:
    print(e)
print(ipaddress.ip_network("10.0.0.1/24", strict=False))
```

```text
10.0.0.1/24 has host bits set
10.0.0.0/24
```

A network is given by an address with zero host bits. The `ipaddress` module requires this by default (`strict=True`); with `strict=False` the extra bits are silently zeroed, and a configuration mistake goes unnoticed.

### How many hosts in `/31` and `/32`

```python
import ipaddress

print(list(ipaddress.ip_network("10.0.0.0/31").hosts()))
print(list(ipaddress.ip_network("10.0.0.5/32").hosts()))
print(ipaddress.ip_network("10.0.0.0/30").num_addresses - 2)
```

```text
[IPv4Address('10.0.0.0'), IPv4Address('10.0.0.1')]
[IPv4Address('10.0.0.5')]
2
```

The "addresses minus two" formula works down to `/30`. `/31` (RFC 3021) is used for point-to-point links: both addresses are hosts. `/32` is a single host (a loopback address or a route to one machine).

### An address is a number

```python
import ipaddress

a = ipaddress.ip_address("192.168.1.1")
print(int(a), format(int(a), "032b"))
```

```text
3232235777 11000000101010000000000100000001
```

Masking, prefix comparison and route lookup are bit operations on a 32-bit number. So IP addresses must not be compared as strings: `"10.0.0.9" > "10.0.0.10"` is true.

### One port — two sessions behind NAT

Two machines use the same source port 51000. The translation table tells them apart by the internal address and hands out different external ports (see the example in the [advanced theory](advanced.en.md)). If ports run out (about 64 thousand per external address and destination), new connections fail.

## Trade-offs and alternatives

- **NAT** saves addresses and hides the internal structure, but hinders end-to-end connections and complicates diagnostics; the alternative is IPv6.
- **Static routes** are simple and predictable, **dynamic** ones route around failures themselves but need configuration and can spread mistakes (BGP route leaks).
- **In-network fragmentation** vs **PMTUD**: fragmentation is transparent but fragile; PMTUD is more efficient but depends on ICMP.

## Interview questions

**1. How many hosts are in the network `192.168.1.0/26`?**

<details><summary>Answer</summary>

64 addresses, 62 of them for hosts: `2^(32−26) − 2`.

</details>

**2. How does a host decide whether to send a packet directly or to the gateway?**

<details><summary>Answer</summary>

It compares the destination with its own subnet (address + mask). In the subnet — directly, otherwise — to the default gateway.

</details>

**3. What is the default route?**

<details><summary>Answer</summary>

`0.0.0.0/0`: it matches all addresses but has the shortest prefix, so it is used only when there is no more specific route.

</details>

**4. How does a router choose among several matching routes?**

<details><summary>Answer</summary>

The longest matching prefix; on a tie — by metric or administrative distance.

</details>

**5. What does ARP do?**

<details><summary>Answer</summary>

It finds a neighbour's MAC address from its IP on the same network; the request is broadcast, the reply is unicast.

</details>

**6. How does traceroute work?**

<details><summary>Answer</summary>

It sends packets with TTL 1, 2, 3…; each router on the path, having decreased the TTL to zero, returns an ICMP "time exceeded", and so the path is revealed.

</details>

**7. Why is NAT needed and what harm does it do?**

<details><summary>Answer</summary>

It saves public addresses and hides the internal network. It hurts end-to-end connectivity: inbound connections without forwarding do not pass, and some protocols with addresses inside the data break.

</details>

**8. (Trick) Ping works but large pages do not load. What do you check?**

<details><summary>Answer</summary>

MTU and PMTUD: maybe the ICMP "fragmentation needed" is filtered and large packets with DF are silently lost. Check ping with a large size and the DF flag, and reduce the MSS if needed.

</details>

**9. (Trick) Why must IP addresses not be compared as strings?**

<details><summary>Answer</summary>

The lexicographic order of strings differs from the numeric one: `"10.0.0.9" > "10.0.0.10"`. Compare numbers or address objects.

</details>

**10. How does IPv6 differ from IPv4 in network operation?**

<details><summary>Answer</summary>

128-bit addresses; no broadcast (multicast instead); NDP instead of ARP; routers do not fragment; the typical subnet is `/64`; NAT is not needed.

</details>

**11. What is BGP and where is it used?**

<details><summary>Answer</summary>

A protocol for exchanging routes between autonomous systems (providers, large organizations). It selects a path by policy and AS path length.

</details>

**12. What does an address `169.254.x.x` on a host mean?**

<details><summary>Answer</summary>

The host did not get an address via DHCP and assigned itself a link-local address: communication is possible only within its own segment.

</details>

## Cheat sheet

- Hosts in a network: `2^(32−p) − 2` (except `/31`, `/32`).
- Routing: the longest prefix wins; `0.0.0.0/0` is the default.
- TTL −1 at every router; 0 → ICMP "time exceeded".
- Private: `10/8`, `172.16/12`, `192.168/16`.
- IPv6: `/64` subnet, no ARP or broadcast.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Layers and models](../01-layers-and-model/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md): cluster networking and CIDR

## Sources

- [RFC 3021: /31 on point-to-point links](https://www.rfc-editor.org/rfc/rfc3021)
- [RFC 6598: Shared Address Space (100.64.0.0/10)](https://www.rfc-editor.org/rfc/rfc6598)
- [RFC 5737: documentation ranges](https://www.rfc-editor.org/rfc/rfc5737)
- [RFC 4291: IPv6 Addressing Architecture](https://www.rfc-editor.org/rfc/rfc4291)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)

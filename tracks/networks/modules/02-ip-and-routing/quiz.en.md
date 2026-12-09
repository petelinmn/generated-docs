---
title: "Quiz: IP, subnets and routing"
lang: en
track: networks
kind: module
doc: quiz
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: IP, subnets and routing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many host addresses are in the network `192.168.10.0/24`?

- A) 256
- B) 255
- C) 254
- D) 253

<details><summary>Answer</summary>

**C.** There are 256 addresses in total, two are taken: the network address (`.0`) and the broadcast (`.255`).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which route will a host choose for `10.1.2.9` if the table has `10.0.0.0/8`, `10.1.0.0/16`, `10.1.2.0/24` and `0.0.0.0/0`?

- A) `0.0.0.0/0`
- B) `10.0.0.0/8`
- C) `10.1.0.0/16`
- D) `10.1.2.0/24`

<details><summary>Answer</summary>

**D.** The longest matching prefix wins: `/24` is longer than the others.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does this code print?

```python
import ipaddress

net = ipaddress.ip_network("10.0.0.0/22")
for s in net.subnets(new_prefix=24):
    print(s)
```

<details><summary>Answer</summary>

```text
10.0.0.0/24
10.0.1.0/24
10.0.2.0/24
10.0.3.0/24
```

A `/22` holds 1024 addresses, which is four `/24` networks of 256.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is TTL for?

- A) limits the transfer speed
- B) keeps a packet from wandering the network forever
- C) sets the lifetime of an ARP entry
- D) encrypts the header

<details><summary>Answer</summary>

**B.** Each router decreases TTL by 1; at zero the packet is dropped. `traceroute` relies on this.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which prefixes are needed for subnets of 100, 50 and 10 hosts?

- A) `/24`, `/25`, `/27`
- B) `/25`, `/26`, `/28`
- C) `/26`, `/27`, `/29`
- D) `/25`, `/26`, `/27`

<details><summary>Answer</summary>

**B.** For `h` hosts the prefix is `32 − ⌈log₂(h + 2)⌉`: 100 → `/25` (126 hosts), 50 → `/26` (62), 10 → `/28` (14). `/27` is excessive for 10 hosts.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does this code print?

```python
import ipaddress

nets = [ipaddress.ip_network(x) for x in ("192.168.0.0/24", "192.168.1.0/24", "192.168.2.0/24", "192.168.3.0/24")]
print(list(ipaddress.collapse_addresses(nets)))
```

<details><summary>Answer</summary>

```text
[IPv4Network('192.168.0.0/22')]
```

Four adjacent aligned `/24` networks merge into one `/22`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select all correct statements

- [ ] A) IPv6 has broadcast, like IPv4
- [ ] B) IPv6 uses NDP instead of ARP
- [ ] C) NAT lets several private addresses share one public address
- [ ] D) For 4000 bytes of data at an MTU of 1500, IPv4 creates three fragments

<details><summary>Answer</summary>

**B, C, D.** A is wrong: IPv6 has no broadcast, multicast is used instead. The fragments are 1480 + 1480 + 1040 bytes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does PMTUD do and when does it break?

- A) measures latency; breaks under high loss
- B) finds the smallest MTU on the path; breaks if ICMP "fragmentation needed" is filtered
- C) encrypts packets; breaks without a certificate
- D) chooses a route; breaks without BGP

<details><summary>Answer</summary>

**B.** The sender sets the DF bit, and a router replies with an ICMP carrying the allowed size. Without those ICMP messages large packets are silently lost.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does this code print?

```python
import ipaddress

try:
    ipaddress.ip_network("10.0.0.1/24")
except ValueError as e:
    print(e)
print(ipaddress.ip_network("10.0.0.1/24", strict=False))
```

<details><summary>Answer</summary>

```text
10.0.0.1/24 has host bits set
10.0.0.0/24
```

By default `ipaddress` requires zero host bits; `strict=False` silently zeroes them.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Find the bug

```python
sorted(["10.0.0.9", "10.0.0.10", "10.0.0.2"])
```

The author wants to sort the addresses in ascending order.

<details><summary>Answer</summary>

Strings are sorted lexicographically, so `"10.0.0.10"` ends up before `"10.0.0.2"`. The correct way: `sorted(addresses, key=ipaddress.ip_address)` — comparison by numeric value.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Open question

Ping to a server works, but the site on it opens only partially: small requests work, large ones hang. Describe what happened and how you will check.

<details><summary>Key points of a good answer</summary>

- Suspect MTU and PMTUD: large packets with DF are lost if ICMP "fragmentation needed" is filtered.
- Check: ping with a large size and fragmentation forbidden; compare MTUs along the path (tunnels, PPPoE give less than 1500).
- Fix: allow ICMP type 3 code 4, reduce the MSS at the border (MSS clamping) or the interface MTU.

</details>

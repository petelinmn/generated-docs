---
title: "DNS"
lang: en
track: networks
kind: module
doc: overview
slug: 04-dns
part: 1
levels: [1, 2, 3, 4]
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**DNS** (Domain Name System) translates names such as `www.example.com` into IP addresses and stores other data about domains (mail servers, text labels). It is a distributed hierarchical database: the root, top-level domains, the servers of domain owners. A client usually does not ask itself but asks a **recursive resolver**, which walks the hierarchy and **caches** answers for the time set in the record (TTL).

## Key ideas

- A name is read right to left: `www.example.com.` — the root, then `com`, then `example`, then `www`.
- Three server roles: root servers, top-level domain (TLD) servers and the **authoritative** servers of the zone owner.
- Main records: `A` (IPv4), `AAAA` (IPv6), `CNAME` (alias), `MX` (mail), `NS` (zone servers), `TXT` (text).
- An answer is cached for **TTL** seconds; that is why domain changes do not spread instantly.
- Queries go over **UDP** (port 53); large answers and some operations go over TCP.
- The answer "no such name" (**NXDOMAIN**) is cached too.
- An application usually calls the system resolver (`getaddrinfo`) rather than speaking DNS itself.

## Minimal example

```python
import socket

print(socket.getaddrinfo("localhost", 80, socket.AF_INET, socket.SOCK_STREAM)[0][4])
try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

```text
('127.0.0.1', 80)
gaierror
```

## When to use and when not

- ✅ Names instead of addresses, changing servers without changing the name, balancing across several addresses.
- ❌ DNS does not guarantee instant updates and does not encrypt queries by default; it is not suited as the only mechanism for fast failover.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | hierarchy, records, the DNS message, cache and TTL, recursion |
| [2. Advanced](advanced.en.md) | a mini server on sockets, negative caching, TCP and EDNS, TTL strategy, reverse lookups |
| [3. Expert](expert.en.md) | formats, response codes, name compression, DNSSEC, DoT and DoH, gotchas |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 04-dns level 5` |
| 6. Tests | not generated yet — `/learn networks 04-dns level 6` |

## Related materials

- Prerequisites: [IP, subnets and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- Next: [HTTP](../05-http/overview.en.md) and TLS (see the [track](../../overview.en.md) roadmap)
- In other tracks: [Linux](../../../linux/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md) (cluster DNS), [system design](../../../system-design/overview.en.md)
- Application security: [SSRF](../../../application-security/modules/06-ssrf/overview.en.md)

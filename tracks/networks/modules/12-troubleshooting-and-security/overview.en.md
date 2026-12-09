---
title: "Troubleshooting and network security"
lang: en
track: networks
kind: module
doc: overview
slug: 12-troubleshooting-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Troubleshooting and network security

🌐 [Русский](overview.ru.md) · **English**

## In short

When "the network does not work", the problem is looked for layer by layer from the bottom up: is there connectivity to the address (ping, ICMP), what path do the packets take (traceroute), is the port open and does the service answer (a TCP connection, `curl`), what actually travels on the wire (packet capture: `tcpdump`, Wireshark). Network security is built on the same knowledge: a **firewall** passes or blocks packets by rules, a **VPN** builds a protected tunnel over an untrusted network, and typical attacks (address spoofing, SYN flood, request overload) exploit properties of the protocols themselves.

## Key ideas

- Troubleshooting goes by layers: address and route → port → application protocol; one hypothesis is checked at each step.
- ICMP is a control protocol: echo request (ping), "time exceeded" (the basis of traceroute), "fragmentation needed" (the basis of path MTU discovery).
- `ping` gets no reply ≠ the host is unreachable: ICMP is often filtered while the service works; and the other way round.
- Packet capture shows the truth: what was sent, what was received, whether there were retransmissions and resets; filters narrow the stream.
- Firewall: rules are checked in order, the first matching one fires, the default is deny; a **stateful** firewall remembers connections and lets replies to outgoing requests in.
- A VPN encapsulates packets in other packets: this adds headers and lowers the effective MTU.
- Typical defences: SYN cookies against SYN flood, rate limiting (token bucket), reverse path checks against address spoofing, only the rules that are needed.

## Minimal example

A traceroute model: every router decrements the TTL, and the one where it reached zero reports itself:

```python
# A path of routers; None is a router that does not send ICMP "time exceeded".
PATH = ["192.168.0.1", "10.1.0.1", None, "198.51.100.1"]
DESTINATION = "198.51.100.77"


def send_probe(ttl):
    """Every router decrements the TTL; the one that sees it reach 0 drops the packet and reports."""
    for router in PATH:
        ttl -= 1
        if ttl == 0:
            return ("time-exceeded", router)
    return ("echo-reply", DESTINATION)


for ttl in range(1, 6):
    kind, who = send_probe(ttl)
    print(ttl, who or "*", kind if who else "(no answer)")
```

```text
1 192.168.0.1 time-exceeded
2 10.1.0.1 time-exceeded
3 * (no answer)
4 198.51.100.1 time-exceeded
5 198.51.100.77 echo-reply
```

The third router does not send ICMP "time exceeded", so there is an asterisk in its place, and the packet with TTL 5 reaches the destination.

## When to use and when not

- ✅ Step-by-step diagnosis when a service is unreachable, with high latency, with packet loss.
- ✅ Packet capture when application logs and metrics do not explain the behaviour.
- ❌ Do not run capture and scanning on other people's networks without permission.
- ❌ Do not rely on a single `ping` as proof that a service works.

## Levels of this material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | order of diagnosis, ICMP and ping, traceroute, reading packets, firewall |
| [2. Advanced theory](advanced.en.md) | packet capture and filters, stateful firewall, VPN and MTU, SYN flood and SYN cookies, rate limiting |
| [3. Expert theory](expert.en.md) | reference of commands and filters, gotchas (ping and port, MTU and ICMP, address spoofing), interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 12-troubleshooting-and-security level 5` |
| 6. Tests | not generated yet — `/learn networks 12-troubleshooting-and-security level 6` |

## Related materials

- Prerequisites: [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md), [TLS](../06-tls/overview.en.md)
- Previous module: [load balancing, proxies and CDN](../11-load-balancing-and-cdn/overview.en.md)
- In other tracks: [Linux: networking](../../../linux/modules/10-networking/overview.en.md), [Linux: security](../../../linux/modules/16-security/overview.en.md), [cryptography: TLS](../../../cryptography/modules/09-tls/overview.en.md)

---
title: "Computer networks"
lang: en
track: networks
kind: track
doc: overview
slug: networks
tags: [computer-science, networking, tcp, http]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-30
---

# Computer networks

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Computer networking is the set of protocols that let programs on different machines exchange data over an unreliable medium. Protocols are stacked in layers: each solves its own problem and relies on the one below. The track goes from addresses and packets to TCP, DNS, TLS and HTTP and teaches you to find the layer where things broke.

**Prerequisites:** basic programming and the command line.

Unfamiliar terms are explained in the [glossary](glossary.en.md): on the site they are highlighted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Language of the examples | Python 3.12+ |
| Project manager | [uv](https://docs.astral.sh/uv/) |
| Module code | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Run all module tests | `uv run pytest` inside `code/` |
| Run one example | `uv run python examples/ex01_name.py` |

## Roadmap

Default module detail level: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Layers and models](modules/01-layers-and-model/overview.en.md) — OSI and TCP/IP, encapsulation, latency and bandwidth
- [02 · IP, subnets and routing](modules/02-ip-and-routing/overview.en.md) — IPv4 and IPv6, CIDR, NAT, ARP, ICMP, an overview of BGP
- [03 · TCP and UDP](modules/03-tcp-and-udp/overview.en.md) — ports, handshake, reliability, windows, connection states
- [04 · DNS](modules/04-dns/overview.en.md) — hierarchy, record types, recursion, TTL and caching
- [05 · HTTP](modules/05-http/overview.en.md) — methods, status codes, headers, caching, cookies, CORS

### Part 2. Advanced topics

- [06 · TLS and certificates](modules/06-tls/overview.en.md) — symmetric and asymmetric encryption, chain of trust, TLS 1.3, mTLS
- [07 · HTTP/2, HTTP/3 and QUIC](modules/07-http2-http3/overview.en.md) — multiplexing, head-of-line blocking, 0-RTT
- [08 · Socket programming](modules/08-sockets/overview.en.md) — client and server, message framing, timeouts, multiplexing
- [09 · Real-time communication and RPC](modules/09-realtime-and-rpc/overview.en.md) — WebSocket, Server-Sent Events, gRPC

### Part 3. Expert topics

- [10 · Congestion control](modules/10-congestion-control/overview.en.md) — slow start, CUBIC, BBR, bufferbloat
- [11 · Load balancing, proxies and CDN](modules/11-load-balancing-and-cdn/overview.en.md) — L4 and L7, reverse proxy, anycast
- [12 · Troubleshooting and network security](modules/12-troubleshooting-and-security/overview.en.md) — ping, traceroute, tcpdump, Wireshark, firewalls, VPN, common attacks

## Related tracks

- [Architecture and system design](../system-design/overview.en.md) — load balancing, caching and reliability at system level
- [Linux](../linux/overview.en.md) — networking tools and configuration
- [Kubernetes](../kubernetes/overview.en.md) — cluster networking uses the same protocols
- [TLS in practice](../cryptography/modules/09-tls/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Unity](../unity/overview.en.md)
- [Web platform](../web-platform/overview.en.md) — what the browser does with the files received over HTTP

## Sources

- [RFC 9293: TCP](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 1034: DNS concepts](https://www.rfc-editor.org/rfc/rfc1034)

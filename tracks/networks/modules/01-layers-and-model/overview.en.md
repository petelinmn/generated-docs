---
title: "Layers and models"
lang: en
track: networks
kind: module
doc: overview
slug: 01-layers-and-model
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Layers and models

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A network is an unreliable medium that carries data in packets. To make it usable, the job was cut into **layers**: each layer solves one problem and relies on the layer below. A program hands data to the top layer, and on the way down each layer adds its own header (encapsulation). The receiver strips the headers in reverse order.

## Key ideas

- In practice the four-layer **TCP/IP** model is what works: link, network (IP), transport (TCP, UDP), application. The seven-layer **OSI** model serves as a vocabulary ("a problem at L7").
- **Encapsulation**: application data is wrapped in a segment, then in a packet, then in a frame.
- Each layer has its own job: the frame reaches the neighbour, the packet reaches the right machine, the segment reaches the right program.
- Headers use **network byte order** (big-endian).
- **Latency** and **bandwidth** are different quantities: latency matters for small exchanges, bandwidth for large ones.
- Transfer time ≈ round-trip time × number of exchanges + size ÷ bandwidth.
- Layers give independence: HTTP does not know whether a packet travels over Wi-Fi or fibre.

## Minimal example

```python
import socket

srv = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
srv.bind(("127.0.0.1", 0))                       # port chosen by the OS
cli = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
cli.sendto(b"ping", ("127.0.0.1", srv.getsockname()[1]))
data, addr = srv.recvfrom(1024)
print(data, addr[0], addr[1] == cli.getsockname()[1])
```

```text
b'ping' 127.0.0.1 True
```

The program does not build headers itself: the kernel adds the UDP, IP and frame headers.

## When to use and when not

- ✅ The layer model helps localise a problem: DNS, TCP, TLS or HTTP.
- ✅ Estimating "how long will the transfer take" from latency and bandwidth.
- ❌ Do not take OSI literally: real protocols do not fit neatly into seven layers.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | layers, encapsulation, latency and bandwidth |
| [2. Advanced](advanced.en.md) | header overhead, MTU and MSS, bandwidth-delay product |
| [3. Expert](expert.en.md) | header reference, checksum, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 01-layers-and-model level 5` |
| 6. Tests | not generated yet — `/learn networks 01-layers-and-model level 6` |

## Related materials

- Next: [IP, subnets and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- In other tracks: [sockets and system calls in operating systems](../../../operating-systems/overview.en.md), [Linux](../../../linux/overview.en.md), [system design](../../../system-design/overview.en.md)

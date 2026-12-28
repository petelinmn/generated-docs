---
title: "Layers and models: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 01-layers-and-model
part: 1
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-28
---

# Layers and models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic programming · **Time:** ~1 h

## What this module is about

A network is a set of agreements (protocols), and the first thing to understand is how tasks are spread across layers and what determines speed. By the end of the module the reader can:

- name the four TCP/IP layers and their tasks and translate them into the terms L3, L4, L7;
- explain encapsulation and count the overhead of headers;
- tell latency from bandwidth and estimate transfer time;
- choose what exactly to speed up: the channel or the number of exchanges.

## The model: a letter in several envelopes

Data transfer over a network works like a letter put into envelopes: each layer adds its own “envelope” (a header) with an address meaningful to it. The **application** layer defines the meaning of the message (HTTP, DNS), the **transport** layer delivers it to the right program by **port** (TCP — reliably, UDP — without guarantees), the **network** layer carries the packet between networks by **IP address**, the **link** layer passes the frame to the neighbouring device by the interface address (MAC). The receiver removes the envelopes in the reverse order. Such a split allows changing one layer without touching the others: the same HTTP goes over Wi-Fi or a cable. Speed is determined by two different quantities: **latency** (RTT — round-trip time) and **bandwidth** (bits per second).

```mermaid
flowchart TB
  A["Application: HTTP request"] --> T["Transport: + TCP header (ports)"]
  T --> N["Network: + IP header (addresses)"]
  N --> L["Link: + Ethernet header (MAC)"]
  L --> W["wire / radio"]
```

## Why it matters

When a page does not open, the cause may be Wi-Fi, an address, DNS, TCP or the server itself. The layer model gives an order of checks: from the bottom up.

## The four TCP/IP layers

| Layer | What it solves | Unit of data | Examples |
|---|---|---|---|
| Application | meaning of the exchange | message | HTTP, DNS, TLS |
| Transport | delivery to the right program | segment (TCP), datagram (UDP) | TCP, UDP |
| Network (internet) | delivery to the right machine across many networks | packet | IP, ICMP |
| Link | delivery to a neighbour in one network | frame | Ethernet, Wi-Fi |

The seven-layer **OSI** model splits the same tasks in more detail: physical, data link, network, transport, session, presentation, application. In conversation "L3" is the network layer (IP), "L4" is transport, "L7" is application.

## Encapsulation

The sender wraps data in headers like a letter in envelopes. Below is a simplified assembly: headers without checksums, just to see how the size grows.

```python
import struct

payload = b"GET / HTTP/1.1\r\n\r\n"
segment = struct.pack("!HHII", 52000, 80, 1, 0) + payload   # ports, seq, ack + data
packet = (struct.pack("!BBH", 0x45, 0, 20 + len(segment)) + b"\x00" * 4
          + struct.pack("!BB", 64, 6) + b"\x00\x00"
          + bytes([10, 0, 0, 1]) + bytes([10, 0, 0, 2]) + segment)
frame = bytes.fromhex("aabbccddeeff") + bytes.fromhex("112233445566") + struct.pack("!H", 0x0800) + packet
print(len(payload), len(segment), len(packet), len(frame))
```

```text
18 30 50 64
```

18 bytes of data became a 30-byte segment (+12 of header), a 50-byte packet (+20) and a 64-byte frame (+14). The receiver strips the headers in reverse order: frame → packet → segment → data.

## What each layer does

- **Link**: interface addresses (MAC), delivery within one network.
- **Network**: IP addresses, choosing a route through intermediate nodes (routers).
- **Transport**: **ports** tell programs on one machine apart; TCP adds reliability, UDP does not.
- **Application**: the format and meaning of messages.

A program talks to the transport layer through a **socket**; the kernel adds the headers below:

```python
import socket

srv = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
srv.bind(("127.0.0.1", 0))
cli = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
cli.sendto(b"ping", ("127.0.0.1", srv.getsockname()[1]))
data, addr = srv.recvfrom(1024)
print(data, addr[0], addr[1] == cli.getsockname()[1])
```

```text
b'ping' 127.0.0.1 True
```

## Latency and bandwidth

- **Latency** — how long one bit or one packet takes. Measured in milliseconds.
- **Bandwidth** — how many bits per second can pass.
- **RTT** (round-trip time) — the time there and back.

A rough estimate: `time = exchanges × RTT + size × 8 / bandwidth`.

| Request (RTT 50 ms, one round trip) | Latency | Transfer | Total |
|---|---|---|---|
| 1 MB, 100 Mbit/s | 0.050 s | 0.080 s | 0.130 s |
| 1 KB, 100 Mbit/s | 0.050 s | 0.00008 s | 0.0501 s |
| 1 MB, 1 Gbit/s | 0.050 s | 0.008 s | 0.058 s |

For 1 KB almost all the time is latency (0.05 of 0.0501 s), so a faster link will not help it. For 1 MB a 10× bandwidth increase cut the time from 0.130 to 0.058 s, but not by 10×: the RTT stayed.

## Beginner mistakes

- ❌ "A gigabit link gives a gigabyte per second" → ✅ 1 Gbit/s is 125 MB/s before counting headers.
- ❌ Treating slow responses with more bandwidth when latency is the culprit → ✅ first find out what is actually limiting.
- ❌ Assuming header byte order matches the CPU → ✅ the network uses big-endian (`!` in `struct`).

## Input data of the scenario

Header sizes are taken for Ethernet, IPv4 without options and TCP without options.

## A scenario: why a page opens slowly

A user complains about slow loading. The model counts the time to get an object as a sum of steps: address lookup (DNS), TCP connection setup, TLS negotiation, a request with a response and data transfer with the frame headers. Four networks (RTT 100 and 20 ms, 20 and 200 Mbit/s) are compared for a 500 KB page and a 2 KB API response. The model is simplified: it ignores TCP slow start ([module 10](../10-congestion-control/basics.en.md)) and losses.

The calculation model: every frame carries 54 bytes of headers (Ethernet 14, IPv4 20, TCP 20) and up to 1460 bytes of data. The time to load one object is made of round trips for DNS, TCP and TLS (one for TLS 1.3), the request itself and the transfer of the bytes. A reused connection skips the first three.

```mermaid
sequenceDiagram
    participant C as Client
    participant D as DNS
    participant S as Server
    C->>D: name (1 RTT)
    C->>S: TCP handshake (1 RTT)
    C->>S: TLS 1.3 (1 RTT)
    C->>S: request (1 RTT)
    S-->>C: body: bytes on the wire × 8 / bandwidth
```

```text
frames for 1 MB: 685 | wire bytes: 1036990
payload share, 10-byte message: 16% | 1460-byte: 96.4%
```

| Conditions | 500 KB page | 2 KB API response |
|---|---|---|
| RTT 100 ms, 20 Mbit/s | 0.607 s | 0.401 s |
| RTT 100 ms, 200 Mbit/s | 0.421 s | 0.400 s |
| RTT 20 ms, 20 Mbit/s | 0.287 s | 0.081 s |
| RTT 20 ms, 200 Mbit/s | 0.101 s | 0.080 s |

| 2 KB response at RTT 100 ms, 20 Mbit/s | Time |
|---|---|
| the connection is already open | 0.101 s |
| TLS 1.2 (two round trips) | 0.501 s |

### Walkthrough

- The frame headers are 54 bytes (Ethernet 14 + IPv4 20 + TCP 20). With a segment size of 1460 bytes the payload is 96.4% of the frame, while a 10-byte message takes only 16%: many small messages spend the channel on headers. A megabyte fits in 685 frames and becomes 1,036,990 bytes on the wire.
- A 500 KB page: at RTT 100 ms a channel 10 times wider reduces the time from 0.607 to 0.421 s — only 1.4 times, while at RTT 20 ms the same growth of the channel speeds it up from 0.287 to 0.101 s. The smaller the data relative to RTT, the less use bandwidth is.
- A 2 KB API response: in all networks the time is determined by latency (0.400 and 0.401 s at 100 ms, 0.080 and 0.081 s at 20 ms): a tenfold channel changes nothing. Four exchanges (DNS, TCP, TLS, request) of 100 ms each are 0.4 s to the first byte.
- Reusing a connection removes three of the four exchanges: 0.101 s instead of 0.401 s. TLS 1.2 with two exchanges instead of one adds another 0.1 s (0.501 s). So in practice the number of exchanges is reduced (keep-alive, HTTP/2, a CDN near the user), not only the channel widened.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| finding the cause of “does not open” | going through layers from the bottom up | changing settings at random |
| estimating whether a faster plan helps | the model “exchanges × RTT + size / channel” | counting only megabits |
| many small messages | batching, one persistent channel | a separate connection for each |
| data far from the user | a CDN, regional servers ([module 11](../11-load-balancing-and-cdn/overview.en.md)) | only widening the channel |
| protecting transfer | encryption over the channel ([TLS](../06-tls/overview.en.md)) | hoping for a closed network |
| discussing architecture | the terms L3, L4, L7 | “network” without naming the layer |

Comparison with analogues: The seven-layer OSI model splits the same tasks in more detail (session and presentation are part of the TCP/IP application layer), and in conversation the numbers of its layers are used more often: L3 — IP, L4 — transport, L7 — application. TCP/IP describes what really works on the internet. L4 balancers look at addresses and ports, L7 balancers at the HTTP content ([module 11](../11-load-balancing-and-cdn/overview.en.md)). Encryption of a connection on top is covered in [module 06](../06-tls/overview.en.md) and in the [cryptography track](../../../cryptography/modules/09-tls/overview.en.md).

## Try it yourself

1. Replace TLS 1.3 with TLS 1.2 for the API response at RTT 100 ms and 200 Mbit/s. How long does loading take?
2. Load 5 MB at RTT 20 ms. How long does loading take with a 200 Mbit/s and a 2 Gbit/s channel?
3. For a 500 KB page at RTT 100 ms and 20 Mbit/s use an already open connection. How much time is saved?

<details>
<summary>Answers</summary>

1. About 0.5 s: 0.1 s for DNS, 0.1 s for TCP, 0.2 s for TLS 1.2, 0.1 s for the request. A 200 Mbit/s channel hardly matters since the data is small.
2. 0.287 s and 0.101 s: a tenfold channel reduces the time by less than a factor of three because 0.08 s is latency at connection setup and the request.
3. 0.307 s instead of 0.607 s: an open connection removes 0.3 s (DNS, TCP, TLS). For small objects the saving is the main part of the time.

</details>

## Summary

- A network is split into layers: link, network, transport, application; each adds its own header (encapsulation).
- An IP address points to a machine, a port to a program, a MAC to a neighbour on the link.
- Headers take bytes: small messages are inefficient.
- Latency and bandwidth are different quantities; for small exchanges latency decides.
- One speeds up what limits: the channel or the number of exchanges.

**Next:** how a packet finds its way between networks — IP addresses and routing — is in [module 02](../02-ip-and-routing/basics.en.md).

## Related materials

- [Module overview](overview.en.md), next — [advanced theory](advanced.en.md)
- Next modules: [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 1122: Requirements for Internet Hosts — Communication Layers](https://www.rfc-editor.org/rfc/rfc1122)
- [RFC 791: Internet Protocol](https://www.rfc-editor.org/rfc/rfc791)
- [Python: the socket module](https://docs.python.org/3/library/socket.html)
- [Python: the struct module](https://docs.python.org/3/library/struct.html)

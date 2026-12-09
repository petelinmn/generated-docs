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
updated: 2026-12-09
---

# Layers and models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic programming · **Time:** ~1 h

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

```python
def transfer_time(size_bytes, bandwidth_bps, rtt_s, round_trips=1):
    return round_trips * rtt_s + size_bytes * 8 / bandwidth_bps

print(f"{transfer_time(1_000_000, 100e6, 0.05):.3f}")   # 1 MB, 100 Mbit/s, RTT 50 ms
print(f"{transfer_time(1_000, 100e6, 0.05):.4f}")       # 1 KB
print(f"{transfer_time(1_000_000, 1000e6, 0.05):.3f}")  # 1 MB, 1 Gbit/s
```

```text
0.130
0.0501
0.058
```

For 1 KB almost all the time is latency (0.05 of 0.0501 s), so a faster link will not help it. For 1 MB a 10× bandwidth increase cut the time from 0.130 to 0.058 s, but not by 10×: the RTT stayed.

## Beginner mistakes

- ❌ "A gigabit link gives a gigabyte per second" → ✅ 1 Gbit/s is 125 MB/s before counting headers.
- ❌ Treating slow responses with more bandwidth when latency is the culprit → ✅ first find out what is actually limiting.
- ❌ Assuming header byte order matches the CPU → ✅ the network uses big-endian (`!` in `struct`).

## Related materials

- [Module overview](overview.en.md), next — [advanced theory](advanced.en.md)
- Next modules: [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 1122: Requirements for Internet Hosts — Communication Layers](https://www.rfc-editor.org/rfc/rfc1122)
- [RFC 791: Internet Protocol](https://www.rfc-editor.org/rfc/rfc791)
- [Python: the socket module](https://docs.python.org/3/library/socket.html)
- [Python: the struct module](https://docs.python.org/3/library/struct.html)

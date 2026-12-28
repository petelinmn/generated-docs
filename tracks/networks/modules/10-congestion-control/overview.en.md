---
title: "Congestion control"
lang: en
track: networks
kind: module
doc: overview
slug: 10-congestion-control
part: 3
levels: [1, 2, 3, 4]
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-28
---

# Congestion control

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The network is shared, and if every sender transmits at its limit, routers overflow, packets are lost, and retransmissions only make things worse. **Congestion control** is a set of rules in [TCP](../03-tcp-and-udp/overview.en.md) (and in QUIC) by which a sender picks its own rate: it keeps a **congestion window** (`cwnd`) — how many bytes may be in flight without acknowledgment — grows it carefully and cuts it sharply when it sees signs of congestion.

## Key ideas

- A sender's rate is limited by its window: `rate ≈ window / RTT`; to fill a link the window must be at least the **bandwidth-delay product** (BDP).
- The sender's window is the minimum of `cwnd` (its estimate of the network) and the receiver's window `rwnd` (the receiver's estimate of its buffers).
- **Slow start**: the window doubles every RTT until a loss or a threshold.
- **Congestion avoidance**: after that the window grows by one segment per RTT and is halved on a loss — the **AIMD** scheme.
- Modern algorithms: **CUBIC** (the Linux default) grows with a cubic function, **BBR** estimates bandwidth and delay and does not wait for losses.
- Buffers that are too large in the network cause **bufferbloat**: no losses, but delay grows to hundreds of milliseconds.
- Short transfers pass almost entirely in slow start, so the initial window and RTT matter for them, not bandwidth.

## Minimal example

How many bytes must be in flight to fill a 100 Mbit/s link with a 50 ms delay, and what a 64 KB window gives:

`BDP = 100 Mbit/s / 8 × 0.050 s = 625,000` bytes. The rate does not exceed `window / RTT`:

| Window, bytes | Rate |
|---|---|
| 65,535 | 10.5 Mbit/s |
| 625,000 | 100 Mbit/s |

## When to use and when not

- ✅ Understanding congestion control matters when tuning servers, analyzing slow transfers and choosing an algorithm (CUBIC or BBR).
- ✅ For estimating transfer speed over a network with high delay and losses.
- ❌ For transfers in a local network with minimal RTT the details of the algorithm hardly affect the result.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why it is needed, windows, BDP, slow start, AIMD |
| [2. Advanced](advanced.en.md) | Reno and CUBIC, fairness, bufferbloat, ECN and AQM, BBR, the Mathis model |
| [3. Expert](expert.en.md) | reference of algorithms and settings, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 10-congestion-control level 5` |
| 6. Tests | not generated yet — `/learn networks 10-congestion-control level 6` |

## Related materials

- Prerequisites: [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md), [socket programming](../08-sockets/overview.en.md)
- Next: [load balancing, proxies and CDN](../11-load-balancing-and-cdn/overview.en.md) and the other modules of the [track](../../overview.en.md) roadmap
- In other tracks: [operating systems](../../../operating-systems/overview.en.md), [Linux](../../../linux/overview.en.md)

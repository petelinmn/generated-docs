---
title: "Congestion control: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 10-congestion-control
part: 1
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# Congestion control: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [IP and routing](../02-ip-and-routing/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 03](../03-tcp-and-udp/basics.en.md) showed that TCP repeats lost segments, and [module 01](../01-layers-and-model/basics.en.md) that speed depends on latency and bandwidth. The question remains how much data a sender may keep in the network without knowing its state. By the end of the module the reader can:

- explain the receive window, the congestion window and their roles;
- compute the bandwidth-delay product;
- describe slow start and AIMD (the “sawtooth”);
- understand why short transfers do not use the channel fully.

## The model: a stream of water in a pipe

A sender does not know how loaded the network is, so it limits itself. The **receive window** limits the amount of unacknowledged data by what the receiver is ready to take. The **congestion window** (cwnd) is the sender's own estimate of how much the network can bear. The minimum of the two is actually sent. The analogy is a pipe: its capacity equals the width (bandwidth) multiplied by the length (latency) — this is the **BDP**. If less is poured in, the channel idles; if more, the water (packets) accumulates in the router queue and is finally lost. The sender looks for the boundary by trial: **slow start** doubles the window each round until the threshold or a loss; then **congestion avoidance** grows by a segment per round, and on a loss halves the window: **AIMD** (additive increase, multiplicative decrease). The result is a “sawtooth”.

```mermaid
flowchart LR
  A["slow start<br/>window x2 per round"] -->|threshold| B["growth by 1 per round"]
  B -->|loss: queue overflow| C["window / 2"]
  C --> B
```

## Why it matters

A sender does not know what rate the network can bear along the whole path: the routers between it and the receiver are shared with many others. If everyone sends too much, queues in routers overflow, packets are dropped, TCP repeats them, and the load grows even more. To prevent this, TCP picks its rate itself from indirect signs: whether acknowledgments arrive, how delay changes.

## Windows: what limits the sender

A TCP sender has two limits on the number of unacknowledged bytes:

- the **receiver window** `rwnd` — how much the receiver is ready to accept (it arrives in TCP headers, see [TCP and UDP](../03-tcp-and-udp/basics.en.md));
- the **congestion window** `cwnd` — the sender's estimate of how much the network can bear; it exists only at the sender and is not transmitted over the network.

No more than `min(cwnd, rwnd)` bytes may be in flight. Data goes out one window per round-trip time (RTT), so the rate is `≈ window / RTT`.

## The bandwidth-delay product

For a link to be full, exactly as much data must be "flying" as the path holds: **BDP = bandwidth × RTT**. If the window is smaller than the BDP, the sender idles waiting for acknowledgments, and the rate is set by the window, not by the link:

```python
def bdp_bytes(bits_per_second, rtt_seconds):
    """Bandwidth-delay product: how many bytes must be in flight to fill the path."""
    return bits_per_second / 8 * rtt_seconds

link, rtt = 100e6, 0.050                      # 100 Mbit/s, 50 ms round trip
print(f"BDP: {bdp_bytes(link, rtt):.0f} bytes")

# throughput is capped by window / RTT, whatever the link speed is
for window in (65535, 625000):
    print(f"window {window:>6} B -> {window * 8 / rtt / 1e6:6.1f} Mbit/s")
```

```text
BDP: 625000 bytes
window  65535 B ->   10.5 Mbit/s
window 625000 B ->  100.0 Mbit/s
```

For a 100 Mbit/s link with a 50 ms RTT, 625,000 bytes must be in flight. The classic window of 65,535 bytes (the maximum without window scaling, RFC 7323) gives only 10.5 Mbit/s — on any link.

## Slow start

While the sender has no information about the network, it starts with a small window (in modern systems the initial window is 10 segments, RFC 6928) and **doubles** it every RTT: each acknowledgment increases `cwnd` by a segment. The name "slow" is historical: compared with sending the whole window at once it is careful, but the growth is exponential. How many round trips are needed to transfer data of different sizes with initial windows of 10 and 3 segments (a segment is 1460 bytes):

```python
MSS = 1460                                    # typical payload of one segment in bytes

def rounds_to_send(total_bytes, initial_window):
    """Slow start: cwnd (in segments) doubles every round trip; no loss, no limits."""
    cwnd, sent, rounds = initial_window, 0, 0
    while sent < total_bytes:
        sent += cwnd * MSS
        cwnd *= 2
        rounds += 1
    return rounds

for size in (10_000, 100_000, 1_000_000):
    print(size, rounds_to_send(size, 10), rounds_to_send(size, 3))    # IW10 (RFC 6928) vs IW3
```

```text
10000 1 2
100000 3 5
1000000 7 8
```

A 100 KB file goes in 3 RTTs with an initial window of 10 and in 5 with 3. An important conclusion follows: short transfers (web pages, API replies) pass almost entirely in slow start, and their time is determined by the number of RTTs, not by bandwidth.

## Congestion avoidance and AIMD

Slow start continues up to the **threshold** `ssthresh`, then the window grows linearly, **by one segment per RTT** (congestion avoidance). When the sender notices a loss, it concludes the network is congested and **halves** the window. This rule is called **AIMD** (additive increase, multiplicative decrease). A model at the level of round trips: the link holds 64 segments (path plus queue), losses happen when it is exceeded:

```python
def reno(capacity, rounds, initial=10):
    """Per-round-trip model of TCP Reno on a path that holds `capacity` segments."""
    cwnd, ssthresh, history = initial, 10_000, []
    for _ in range(rounds):
        history.append(cwnd)
        if cwnd > capacity:                   # the queue overflowed: a loss was detected
            ssthresh = max(cwnd // 2, 2)      # multiplicative decrease
            cwnd = ssthresh
        elif cwnd < ssthresh:
            cwnd = min(cwnd * 2, ssthresh)    # slow start: exponential growth
        else:
            cwnd += 1                         # congestion avoidance: +1 segment per RTT
    return history

print(reno(capacity=64, rounds=40))
```

```text
[10, 20, 40, 80, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41]
```

The window doubles (10, 20, 40, 80), at 80 it exceeds the capacity of 64, on the loss the threshold becomes 40 and the window drops to it, then grows linearly to 65 and falls again to 32. This "sawtooth" is the characteristic shape of a TCP Reno window graph.

## How a sender learns about a loss

- A retransmission **timeout**: no acknowledgment arrived within the computed time; the heaviest signal, the window returns to the minimum.
- **Three duplicate acknowledgments**: the receiver keeps acknowledging the last segment received in order, so one segment was lost while the following ones arrived. The sender repeats the lost segment at once (fast retransmit) and only halves the window.
- Modern algorithms also use RTT growth and ECN marks (see the [advanced theory](advanced.en.md)).

## Beginner mistakes

- ❌ Thinking that rate is set only by link bandwidth → ✅ it is limited by the window and RTT: `window / RTT`.
- ❌ Expecting a short request to speed up to link rate → ✅ it ends while still in slow start.
- ❌ Confusing `rwnd` and `cwnd` → ✅ the first is announced by the receiver, the second computed by the sender.
- ❌ Treating every loss as a sign of congestion → ✅ on wireless links losses can be random, but classic algorithms still reset the window.

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required. Run: `python app.py`. The numbers come from a model, not from a real network; real implementations (CUBIC, BBR) grow the window differently.

## A scenario: why a short download does not use the whole channel speed

A sender with an algorithm in the spirit of TCP Reno transfers a file through a bottleneck: a 20 Mbit/s channel, RTT 50 ms, a router queue of 20 segments. The model computes the congestion window (cwnd) by rounds: doubling in slow start, then growth by 1 per round, on queue overflow a loss and a halving. For files from 100 KB to 100 MB it is measured what share of the channel can be used. The model is simplified: losses happen only on queue overflow, and the duration of a round is not less than RTT and the transmission time of the burst.

`app.py`:

```python
MSS = 1460                     # bytes per segment
RTT = 0.05                     # s, propagation round trip
LINK = 20e6                    # bit/s bottleneck
BDP = int(LINK * RTT / 8 / MSS)  # segments that fit "in the pipe"
QUEUE = 20                     # extra segments the router can buffer

def transfer(size_bytes, init_cwnd=10, ssthresh=64):
    """Reno-like sender. Returns (seconds, rounds, losses, window per round)."""
    segments = -(-size_bytes // MSS)
    cwnd, sent, elapsed, rounds, losses, trace = init_cwnd, 0, 0.0, 0, 0, []
    while sent < segments:
        burst = min(cwnd, segments - sent)
        sent += burst
        rounds += 1
        trace.append(cwnd)
        # a round lasts one RTT, or longer when the burst needs more time on the link
        elapsed += max(RTT, burst * MSS * 8 / LINK)
        if cwnd > BDP + QUEUE:                        # the queue overflows: a loss
            losses += 1
            ssthresh = max(cwnd // 2, 2)
            cwnd = ssthresh                           # multiplicative decrease
        elif cwnd < ssthresh:
            cwnd = min(cwnd * 2, ssthresh)            # slow start: double per round
        else:
            cwnd += 1                                 # additive increase
    return elapsed, rounds, losses, trace

print("BDP:", BDP, "segments =", BDP * MSS, "bytes in flight to fill the link")
for label, size in (("100 KB", 100_000), ("1 MB", 1_000_000), ("10 MB", 10_000_000),
                    ("100 MB", 100_000_000)):
    seconds, rounds, losses, trace = transfer(size)
    bps = size * 8 / seconds
    print(f"{label:7} {seconds:6.2f} s, {bps / 1e6:5.1f} Mbit/s "
          f"({bps / LINK:4.0%} of the link), losses {losses}")

seconds, rounds, losses, trace = transfer(10_000_000)
print("window for the first 12 rounds:", trace[:12])
print("sawtooth visible (window drops after a loss):",
      any(b < a for a, b in zip(trace, trace[1:])))

print("initial window 10 vs 1, 100 KB:",
      f"{transfer(100_000, init_cwnd=10)[0]:.2f} s vs {transfer(100_000, init_cwnd=1)[0]:.2f} s")
```

```text
BDP: 85 segments = 124100 bytes in flight to fill the link
100 KB    0.15 s,   5.3 Mbit/s ( 27% of the link), losses 0
1 MB      0.65 s,  12.3 Mbit/s ( 62% of the link), losses 0
10 MB     4.60 s,  17.4 Mbit/s ( 87% of the link), losses 1
100 MB   45.19 s,  17.7 Mbit/s ( 89% of the link), losses 16
window for the first 12 rounds: [10, 20, 40, 64, 65, 66, 67, 68, 69, 70, 71, 72]
sawtooth visible (window drops after a loss): True
initial window 10 vs 1, 100 KB: 0.15 s vs 0.35 s
```

### Walkthrough

- To fill the channel the network must hold 85 segments (124,100 bytes) — this is the **bandwidth-delay product** (BDP). The sender starts with a window of 10 segments and cannot occupy the channel at once.
- A 100 KB file fit in 3 rounds and used 27% of the channel: most of the time went into ramp-up, not into transmission. For 1 MB — 62%, for 10 MB — 87%, for 100 MB — 89%. The shorter the transfer, the more it depends on RTT rather than on the width of the channel.
- The window first doubles (`10, 20, 40, 64`) up to the slow start threshold, then grows by 1 per round. When the window exceeds the BDP plus the queue, segments are lost and the window is halved — the “sawtooth” (`sawtooth visible: True`). The average window is below the maximum, so even a long transfer does not fill the channel at 100%.
- An initial window of 10 segments instead of one shortened the load of 100 KB from 0.35 to 0.15 s: short transfers gain from a larger starting window.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| short requests and responses | a large initial window, reusing a connection | a new connection for each request |
| large downloads | let the window grow, parallel streams are not needed | dozens of parallel connections |
| channels with a large BDP (satellite, intercontinental) | buffer tuning, BBR | default values |
| streaming video, calls | UDP/QUIC with own rate control | TCP without adaptation |
| congested routers | a small queue with active management | giant buffers (latency grows) |
| diagnosing “slow with a fast channel” | measure RTT, losses and the window | changing the plan |

Comparison with analogues: Reno and its descendant CUBIC react to a loss: they grow until they lose a packet. BBR estimates bandwidth and latency directly and therefore works better on networks with random losses. Large buffers in routers raise utilisation but increase latency (bufferbloat), small ones do the opposite. QUIC ([module 07](../07-http2-http3/overview.en.md)) implements congestion control in user space. Balancers and CDNs ([module 11](../11-load-balancing-and-cdn/overview.en.md)) bring the server closer to the user, reducing RTT and speeding up window growth.

## Try it yourself

1. Set `QUEUE = 0`. How do utilisation of the channel for 100 MB and the number of losses change?
2. Increase the channel to 100 Mbit/s (recompute `BDP`). How long does 10 MB take and what share of the channel is used?
3. Set the initial window to 1. How does the load of 100 KB change?

<details>
<summary>Answers</summary>

1. Utilisation falls to 75% with 24 losses (instead of 89% and 16): the queue does not smooth bursts, and the window is cut more often. A large queue (200) gives 99% and one loss, but at the price of latency.
2. 3.65 s and 22% of the channel: the BDP grows to 428 segments, and the transfer ends in the ramp-up phase without reaching the plateau. A wide channel helps a short transfer little.
3. 0.35 s instead of 0.15 s (7 rounds instead of 3): slow start begins with 1, 2, 4, 8, 16, 32, 64 segments.

</details>

## Summary

- The sender is limited by the minimum of the receive window and the congestion window.
- BDP is how much data must be in flight to fill the channel.
- Slow start doubles the window per round, AIMD grows by 1 and halves on a loss.
- Short transfers are limited by RTT and ramp-up, not by the width of the channel.
- Reducing RTT (a CDN, reusing connections) is more useful than widening the channel.

**Next:** how to distribute requests among servers and bring data closer to the user is in [module 11](../11-load-balancing-and-cdn/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md)

## Sources

- [RFC 5681: TCP Congestion Control](https://www.rfc-editor.org/rfc/rfc5681)
- [RFC 6928: Increasing TCP's Initial Window](https://www.rfc-editor.org/rfc/rfc6928)
- [RFC 7323: TCP Extensions for High Performance](https://www.rfc-editor.org/rfc/rfc7323)
- [Van Jacobson, Congestion Avoidance and Control (1988)](https://ee.lbl.gov/papers/congavoid.pdf)

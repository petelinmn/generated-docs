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
updated: 2026-12-09
---

# Congestion control: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [IP and routing](../02-ip-and-routing/overview.en.md) · **Time:** ~1.5 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md)

## Sources

- [RFC 5681: TCP Congestion Control](https://www.rfc-editor.org/rfc/rfc5681)
- [RFC 6928: Increasing TCP's Initial Window](https://www.rfc-editor.org/rfc/rfc6928)
- [RFC 7323: TCP Extensions for High Performance](https://www.rfc-editor.org/rfc/rfc7323)
- [Van Jacobson, Congestion Avoidance and Control (1988)](https://ee.lbl.gov/papers/congavoid.pdf)

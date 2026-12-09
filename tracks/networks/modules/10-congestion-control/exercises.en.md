---
title: "Exercises: congestion control"
lang: en
track: networks
kind: module
doc: exercises
slug: 10-congestion-control
part: 4
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: congestion control

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Window and rate

**Task:** write `required_window(bits_per_second, rtt)` (how many bytes must be in flight) and `max_throughput_mbps(window_bytes, rtt)`. For a 1 Gbit/s link and an 80 ms RTT find the required window, the rate with a 65,535-byte window and with the same window under scaling of 2^7.

**Expected result:**

```text
10000000.0
6.6
839
```

<details><summary>Hint</summary>

BDP = `bit/s / 8 × RTT`; rate = `window × 8 / RTT`, then convert to Mbit/s.

</details>

<details><summary>Solution</summary>

```python
def required_window(bits_per_second, rtt):
    """Bytes in flight needed to keep the path full."""
    return bits_per_second / 8 * rtt


def max_throughput_mbps(window_bytes, rtt):
    return window_bytes * 8 / rtt / 1e6


print(required_window(1e9, 0.080))                       # 1 Gbit/s, 80 ms (transcontinental)
print(round(max_throughput_mbps(65535, 0.080), 1))        # the classic 64 KB window
print(round(max_throughput_mbps(65535 << 7, 0.080)))      # window scale 7 (RFC 7323): x128
```

```text
10000000.0
6.6
839
```

</details>

## 2. 🟡 Transfer rounds

**Task:** write `transfer_rounds(total, initial=10, ssthresh=64, rwnd=None)`: how many RTTs are needed to send `total` bytes: slow start up to `ssthresh`, then +1 segment per RTT; the window is limited by `rwnd` (in segments) if given. A segment is 1460 bytes.

**Expected result:**

```text
13
73
173
```

(for 1 MB, 10 MB and 10 MB with `rwnd=40`)

<details><summary>Hint</summary>

Each round sends `min(cwnd, rwnd)` segments; then `cwnd` grows according to the phase's rules.

</details>

<details><summary>Solution</summary>

```python
MSS = 1460


def transfer_rounds(total, initial=10, ssthresh=64, rwnd=None):
    """Round trips to send `total` bytes: slow start up to ssthresh, then +1 segment per RTT."""
    cwnd, sent, rounds = initial, 0, 0
    while sent < total:
        window = cwnd if rwnd is None else min(cwnd, rwnd)   # the receiver may limit us
        sent += window * MSS
        rounds += 1
        cwnd = min(cwnd * 2, ssthresh) if cwnd < ssthresh else cwnd + 1
    return rounds


print(transfer_rounds(1_000_000))
print(transfer_rounds(10_000_000))
print(transfer_rounds(10_000_000, rwnd=40))
```

```text
13
73
173
```

</details>

## 3. 🔴 The buffer rule

**Task:** model the "sawtooth" of one Reno flow at a bottleneck: the path capacity is `bdp + buffer` segments, and the window moves between `capacity/2` and `capacity`. Compute the average link utilization `min(window, bdp) / bdp` for `bdp = 100` and a buffer of 0, 50 and 100 segments.

**Expected result:**

```text
buffer =   0 segments: 75%
buffer =  50 segments: 96%
buffer = 100 segments: 100%
```

<details><summary>Hint</summary>

Average `min(w, bdp)` over all integers `w` from `capacity // 2` to `capacity`.

</details>

<details><summary>Solution</summary>

```python
def utilization(bdp, buffer):
    """Average link utilization of one Reno flow in steady state.
    The window saws between capacity/2 and capacity, capacity = bdp + buffer (in segments)."""
    capacity = bdp + buffer
    low, high = capacity // 2, capacity
    windows = range(low, high + 1)
    return sum(min(w, bdp) for w in windows) / len(windows) / bdp


bdp = 100
for buffer in (0, 50, 100):
    print(f"buffer = {buffer:>3} segments: {utilization(bdp, buffer):.0%}")
```

```text
buffer =   0 segments: 75%
buffer =  50 segments: 96%
buffer = 100 segments: 100%
```

With a buffer equal to the BDP the window never falls below the BDP, and the link is always full.

</details>

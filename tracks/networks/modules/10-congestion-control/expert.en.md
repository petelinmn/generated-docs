---
title: "Congestion control: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 10-congestion-control
part: 3
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Congestion control: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

- **Reaction to signals.** A loss detected by timeout resets `cwnd` to the minimum and returns the sender to slow start; a loss detected by three duplicate acknowledgments halves the window (Reno) or cuts it to 0.7 (CUBIC) and skips slow start (fast recovery).
- **Sending pace.** The window sets how many bytes are in flight but not how they are spread over time. Without pacing the window leaves as a burst that overflows the queue; BBR and modern kernels spread the sending evenly (the `fq` scheduler).
- **Leaving slow start.** Doubling until the first loss often overshoots the path capacity; HyStart++ (RFC 9406) leaves slow start earlier, upon noticing RTT growth.
- **The receiver window.** Receive-buffer autotuning (in Linux `net.ipv4.tcp_rmem`) raises `rwnd` as needed; window scaling (RFC 7323) allows windows above 64 KB.
- **QUIC.** Congestion control moves out of the kernel into a library; packet numbers are never reused, so there is no "is this a retransmission or the original" ambiguity, and RTT estimation is more accurate.

## Reference

### Algorithms

| Algorithm | Signal | Idea | Notes |
|---|---|---|---|
| Reno / NewReno | losses | AIMD: +1 segment per RTT, ×0.5 on loss | the basis, RFC 5681, 6582 |
| CUBIC | losses | cubic growth from the last loss, ×0.7 | Linux default, RFC 9438 |
| BBR | estimate of BtlBw and RTprop | keeps ~BDP in flight, uses pacing | does not wait for losses, several versions |
| Vegas and similar | RTT growth | react to delay before losses | coexist poorly with loss-based algorithms |

### Linux settings

| Parameter | What it does |
|---|---|
| `net.ipv4.tcp_congestion_control` | the default congestion control algorithm |
| `net.ipv4.tcp_available_congestion_control` | which algorithms are available |
| `net.ipv4.tcp_rmem`, `net.ipv4.tcp_wmem` | minimum, default and maximum of receive and send buffers |
| `net.ipv4.tcp_window_scaling` | window scaling |
| `net.ipv4.tcp_ecn` | use of ECN |
| `ss -ti` | shows `cwnd`, `rtt`, `retrans` for connections |

### Key formulas

| Quantity | Formula |
|---|---|
| BDP | bandwidth × RTT |
| Rate with window W | W / RTT |
| Queue delay | buffer size / link rate |
| Reno rate (Mathis) | 1.22 × MSS / (RTT × √p) |

## Gotchas

### The window, not the link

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

A 65,535-byte window at an 80 ms RTT gives only 6.6 Mbit/s. With window scaling (a factor of 2^7) the same path gives 839 Mbit/s. To fill a 1 Gbit/s link with an 80 ms RTT you need 10 MB in flight.

### Short transfers and RTT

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

Transferring 1 MB takes 13 RTTs, 10 MB takes 73, and if the receiver limits the window to 40 segments, 173. For small objects the time is determined by the number of RTTs.

### The buffer rule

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

If the bottleneck buffer is zero, one Reno flow uses 75% of the link; with a buffer of 50 segments (half the BDP) 96%; with a buffer equal to the BDP 100%. Hence the classic rule "buffer = BDP", but with a large number of flows the buffer can be smaller.

### Other

- The congestion window `cwnd` is not transmitted over the network: it is not visible in headers, only through socket statistics.
- On wireless links a loss does not always mean congestion, but loss-based algorithms still reduce the window.
- Several parallel connections get a proportionally larger share of the link.
- BBR and CUBIC at one bottleneck share the link unevenly; the result depends on the version and the buffer size.
- The default algorithm is set on the sending machine: download speed depends on the server's settings, not the client's.

## Trade-offs and alternatives

- **By losses or by delay.** Losses are a reliable signal with small buffers, but with bufferbloat they come too late; delay reacts sooner but is noisy.
- **Window or pacing.** Pacing smooths bursts but needs accurate timers.
- **Smaller buffers or smart queues.** The best solution is AQM (FQ-CoDel) plus ECN.
- **One connection or several.** Several connections are faster in slow start but unfair to other flows; HTTP/2 and HTTP/3 solve this with multiplexing.

## Interview questions

**1. What is the congestion window and how does it differ from the receiver window?**

<details><summary>Answer</summary>

`cwnd` is the sender's estimate of how much the network can bear; `rwnd` is the buffer size announced by the receiver. `min(cwnd, rwnd)` bytes may be in flight.

</details>

**2. What is the BDP and why is it needed?**

<details><summary>Answer</summary>

The product of bandwidth and RTT: how many bytes must be in flight to fill the link. If the window is smaller, the rate is limited by the window.

</details>

**3. How does slow start work?**

<details><summary>Answer</summary>

The initial window (10 segments) doubles every RTT (each acknowledgment adds a segment) until a loss or the threshold `ssthresh`.

</details>

**4. What is AIMD and why is it fair?**

<details><summary>Answer</summary>

Increase by a segment per RTT and halve on a loss. The increase preserves the difference between windows, while halving reduces it, so flows converge to equal shares.

</details>

**5. How does fast retransmit differ from a timeout?**

<details><summary>Answer</summary>

Three duplicate acknowledgments indicate a loss of one segment while the following ones arrived: the segment is repeated at once and the window is halved. A timeout is a heavier signal: the window is reset to the minimum.

</details>

**6. How does CUBIC differ from Reno?**

<details><summary>Answer</summary>

The window grows as a cubic function of time since the last loss rather than linearly, and it is cut to 0.7 instead of 0.5. This recovers the window faster on long fast paths.

</details>

**7. What is bufferbloat and how do you fight it?**

<details><summary>Answer</summary>

Excess buffers create large delay before losses appear. AQM (CoDel, FQ-CoDel), ECN and sensible buffer sizes help.

</details>

**8. (Trick) The link is 1 Gbit/s, the RTT is 80 ms, and a single flow gets 6 Mbit/s. What do you check?**

<details><summary>Answer</summary>

The window: without window scaling 64 KB / 80 ms ≈ 6.6 Mbit/s. Check window scaling and receive and send buffer sizes, and also losses (the Mathis model).

</details>

**9. (Trick) Why does a small file over a fast link download "slowly"?**

<details><summary>Answer</summary>

The transfer never leaves slow start: time is determined by the number of RTTs (one for each doubling of the window), not by bandwidth.

</details>

**10. How does BBR fundamentally differ from CUBIC?**

<details><summary>Answer</summary>

BBR builds a model of the path (maximum delivery rate and minimum RTT) and keeps about a BDP in flight without waiting for losses. CUBIC reacts to losses.

</details>

**11. What does ECN do?**

<details><summary>Answer</summary>

A router marks packets in the IP header instead of dropping them when the queue grows; the receiver tells the sender, which reduces its window with no data lost.

</details>

**12. What does the speed of one Reno flow depend on in the Mathis model?**

<details><summary>Answer</summary>

On MSS, RTT and the loss fraction: `1.22 × MSS / (RTT × √p)`. Link bandwidth is not in the formula.

</details>

## Cheat sheet

- Rate ≈ window / RTT; window = `min(cwnd, rwnd)`; filling a link = a BDP in flight.
- Slow start: ×2 per RTT; then +1 segment per RTT; loss: ×0.5 (Reno) or ×0.7 (CUBIC); timeout: to the minimum.
- Short transfers live in slow start: count RTTs.
- Big buffer → bufferbloat; cured by AQM (FQ-CoDel) and ECN.
- Reno: `1.22·MSS/(RTT·√p)`; BBR: a model of BtlBw and RTprop; `ss -ti` shows `cwnd`.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md)

## Sources

- [RFC 5681: TCP Congestion Control](https://www.rfc-editor.org/rfc/rfc5681)
- [RFC 9438: CUBIC](https://www.rfc-editor.org/rfc/rfc9438)
- [RFC 9406: HyStart++](https://www.rfc-editor.org/rfc/rfc9406)
- [RFC 7323: TCP Extensions for High Performance](https://www.rfc-editor.org/rfc/rfc7323)
- [Linux: tcp(7)](https://man7.org/linux/man-pages/man7/tcp.7.html)

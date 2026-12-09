---
title: "Congestion control: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 10-congestion-control
part: 3
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Congestion control: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Reno and NewReno

The classic scheme from the [basics](basics.en.md): slow start, then AIMD. On three duplicate acknowledgments Reno does fast retransmit and fast recovery; NewReno (RFC 6582) can recover when several segments are lost in one window. The main flaw for fast long paths: after a loss the window grows by just a segment per RTT, and on a link with a large BDP getting back to the previous rate takes minutes.

## CUBIC

CUBIC (RFC 9438) is the Linux default algorithm. After a loss the window is reduced to 0.7 of the previous value `W_max` and then grows as a cubic function of the time since the last loss: fast at first, slowing near `W_max` (the network was congested there), then cautiously "probing" above. Growth depends on time, not on the number of RTTs, so it is fairer across different RTTs than Reno's:

```python
C, BETA = 0.4, 0.7                            # constants from RFC 9438


def cubic_window(t, w_max):
    """Window (in segments) t seconds after the last loss; w_max was the window at that loss."""
    k = ((w_max * (1 - BETA)) / C) ** (1 / 3)         # time needed to climb back to w_max
    return C * (t - k) ** 3 + w_max


w_max = 100
print(f"after loss: {w_max * BETA:.0f}")
for t in (0, 2, 4, 6, 8):
    print(f"t={t}s  window={cubic_window(t, w_max):6.1f}")
```

```text
after loss: 70
t=0s  window=  70.0
t=2s  window=  95.6
t=4s  window= 100.0
t=6s  window= 102.3
t=8s  window= 121.7
```

After a loss the window is 70, after 4 seconds it is back to 100 (an almost flat section near the previous maximum), then it grows again, faster and faster.

## Fairness

AIMD has an important property: on a shared link flows converge to equal shares. Additive growth does not change the difference between windows, and each halving cuts it in half:

```python
def aimd_two_flows(capacity, w1, w2, rounds):
    for _ in range(rounds):
        if w1 + w2 > capacity:                # the link is overloaded: both flows see a loss
            w1, w2 = w1 / 2, w2 / 2
        else:
            w1, w2 = w1 + 1, w2 + 1           # both add one segment per RTT
    return round(w1, 1), round(w2, 1)


# flow 1 starts with 80 segments, flow 2 with 2: the gap halves at each loss
print(aimd_two_flows(100, 80, 2, 0))
print(aimd_two_flows(100, 80, 2, 100))
print(aimd_two_flows(100, 80, 2, 400))
```

```text
(80, 2)
(38.5, 33.6)
(50.0, 50.0)
```

Starting from 80 and 2 segments, after 400 rounds the flows even out at 50 and 50. But fairness applies to flows with the same RTT: flows with a smaller RTT grow faster and take more. Besides, an application can open several connections and get a larger share.

## Bufferbloat

Routers have buffers to smooth bursts, but a buffer that is too large at the bottleneck breaks loss-based congestion control: losses appear only when the buffer is full, and until then each packet waits in the queue. The added delay equals the buffer size divided by the link rate:

```python
def queue_delay_ms(buffer_bytes, link_bits_per_second):
    """A full buffer adds buffer / rate of waiting time to every packet."""
    return buffer_bytes * 8 / link_bits_per_second * 1000


link = 10e6                                   # a 10 Mbit/s uplink
for buffer in (15_000, 125_000, 1_000_000):
    print(f"buffer {buffer:>8} B -> {queue_delay_ms(buffer, link):6.0f} ms")
```

```text
buffer    15000 B ->     12 ms
buffer   125000 B ->    100 ms
buffer  1000000 B ->    800 ms
```

A 1 MB buffer on a 10 Mbit/s link gives 800 ms of waiting: downloading a large file makes calls and games unresponsive. This is **bufferbloat**. The cures: smart queues (AQM) such as CoDel and FQ-CoDel (RFC 8289, 8290), and ECN.

## ECN and AQM

**ECN** (Explicit Congestion Notification, RFC 3168): a router whose queue is growing does not drop a packet but marks it in the IP header; the receiver tells the sender in TCP, and the sender reduces its window with no data lost. **AQM** (active queue management) is a family of queue algorithms that start dropping or marking packets early, when queue delay grows, rather than when the buffer is full.

## BBR

BBR (Bottleneck Bandwidth and Round-trip propagation time) does not wait for losses. It estimates two parameters of the path: the maximum delivery rate (`BtlBw`) and the minimum RTT (`RTprop`), and controls the sending rate (pacing) so as to keep about a BDP in flight without filling the queue:

```python
# (delivered bytes, interval in seconds, RTT in seconds) measured over recent ACKs
samples = [
    (30_000, 0.010, 0.052),
    (62_000, 0.010, 0.051),       # the fastest delivery rate seen: the bottleneck bandwidth
    (45_000, 0.010, 0.088),       # the queue is filling: RTT grows, rate does not
    (61_000, 0.010, 0.120),
]

btl_bw = max(d / dt for d, dt, _ in samples)         # bytes per second
rt_prop = min(rtt for _, _, rtt in samples)           # propagation delay without queueing
bdp = btl_bw * rt_prop
print(f"BtlBw {btl_bw * 8 / 1e6:.0f} Mbit/s, RTprop {rt_prop * 1000:.0f} ms")
print(f"BDP {bdp:.0f} bytes; BBR keeps about 2*BDP = {2 * bdp:.0f} bytes in flight at most")
```

```text
BtlBw 50 Mbit/s, RTprop 51 ms
BDP 316200 bytes; BBR keeps about 2*BDP = 632400 bytes in flight at most
```

The maximum delivery rate gives the bottleneck bandwidth, the minimum RTT gives the delay without a queue; their product is the BDP. RTT growing at a constant rate means the queue is growing, not the link. BBR works well on paths with random losses and a large RTT, but its coexistence with CUBIC at one bottleneck is contested (versions v2 and v3 address this).

## The Mathis model

For Reno-like algorithms the steady-state rate is approximately `1.22 × MSS / (RTT × √p)`, where `p` is the fraction of lost packets. The rate does not depend on link bandwidth, only on RTT and losses:

```python
from math import sqrt


def mathis_mbps(mss, rtt, loss):
    """Mathis model: steady-state throughput of Reno-like TCP, about 1.22 * MSS / (RTT * sqrt(p))."""
    return 1.22 * mss * 8 / (rtt * sqrt(loss)) / 1e6


for loss in (0.01, 0.001, 0.0001):
    print(f"loss {loss:>7.2%}  RTT 20 ms: {mathis_mbps(1460, 0.020, loss):7.1f} Mbit/s"
          f"   RTT 100 ms: {mathis_mbps(1460, 0.100, loss):6.1f} Mbit/s")
```

```text
loss   1.00%  RTT 20 ms:     7.1 Mbit/s   RTT 100 ms:    1.4 Mbit/s
loss   0.10%  RTT 20 ms:    22.5 Mbit/s   RTT 100 ms:    4.5 Mbit/s
loss   0.01%  RTT 20 ms:    71.2 Mbit/s   RTT 100 ms:   14.2 Mbit/s
```

Even 0.01% loss at a 100 ms RTT limits a flow to about 14 Mbit/s. So losses and RTT matter more than "link width" for the speed of a single TCP flow.

## Best practices

- Measure RTT, losses and the window (`ss -ti` on Linux shows `cwnd`, `rtt`, `retrans`) before changing the algorithm.
- For servers with clients all over the world test both CUBIC and BBR on your own load.
- Enable FQ-CoDel or an equivalent at bottlenecks (a home router, a VPN gateway).
- For short transfers reduce the number of RTTs: keep-alive, HTTP/2 and HTTP/3, nearby points of presence (CDN).
- Do not change system TCP parameters "from internet recipes" without measuring.

## Common mistakes

- ❌ Fixing a slow download by buying a bigger link when losses and RTT are the limit → ✅ look at the Mathis model and connection statistics.
- ❌ Enlarging router buffers "so as not to lose packets" → ✅ this leads to bufferbloat.
- ❌ Opening dozens of parallel connections to go faster → ✅ this is unfair to other flows and worsens congestion.

## Comparison with other technologies

- In QUIC ([HTTP/3](../07-http2-http3/overview.en.md)) congestion control is implemented in user space and can be Reno, CUBIC or BBR; losses are detected by packet numbers.
- In [operating systems](../../../operating-systems/overview.en.md) the algorithm is chosen at the kernel level (in Linux, pluggable modules), and in [Linux](../../../linux/overview.en.md) it is configured through `sysctl`.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md)

## Sources

- [RFC 9438: CUBIC](https://www.rfc-editor.org/rfc/rfc9438)
- [RFC 6582: The NewReno Modification](https://www.rfc-editor.org/rfc/rfc6582)
- [RFC 3168: ECN](https://www.rfc-editor.org/rfc/rfc3168)
- [RFC 8289: CoDel](https://www.rfc-editor.org/rfc/rfc8289)
- [BBR: Congestion-Based Congestion Control (ACM Queue)](https://queue.acm.org/detail.cfm?id=3022184)
- [Mathis et al., The Macroscopic Behavior of the TCP Congestion Avoidance Algorithm](https://dl.acm.org/doi/10.1145/263932.264023)

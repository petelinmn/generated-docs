---
title: "Layers and models: advanced"
lang: en
track: networks
kind: module
doc: advanced
slug: 01-layers-and-model
part: 1
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Layers and models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Header overhead

Each layer eats part of the frame. For Ethernet with IPv4 and TCP without options:

| What | Bytes |
|---|---|
| Preamble and start of frame | 8 |
| Ethernet header | 14 |
| IPv4 header | 20 |
| TCP header | 20 |
| Frame check sequence (FCS) | 4 |
| Inter-frame gap | 12 |

With an MTU of 1500, one frame carries 1460 bytes of data (1500 − 20 − 20); 1538 bytes go over the wire. Efficiency depends on the data size:

```python
for p in (1, 100, 1460):
    wire = p + 20 + 20 + 14 + 4 + 8 + 12      # TCP + IP + Ethernet + FCS + preamble + gap
    print(p, wire, round(p / wire * 100, 1))
```

```text
1 79 1.3
100 178 56.2
1460 1538 94.9
```

Small messages spend the link on headers: that is why they are combined (batching) instead of sent one by one.

## MTU and MSS

**MTU** (maximum transmission unit) is the largest packet a link carries whole; for Ethernet it is 1500 bytes. **MSS** (maximum segment size) is the largest amount of data in a TCP segment: the MTU minus the IP and TCP headers.

```python
mtu = 1500
print(mtu - 20 - 20)      # MSS for IPv4 + TCP without options
```

```text
1460
```

If a packet is larger than the link MTU, IPv4 may split it into **fragments**. 4000 bytes of data with an MTU of 1500 need three fragments (1480 data bytes each, because 20 bytes go to the IP header). Fragmentation is expensive and fragile, so TCP chooses an MSS that avoids it. More in [IP and routing](../02-ip-and-routing/overview.en.md).

## What latency is made of

The delay of one packet is a sum:

| Component | Depends on | Example |
|---|---|---|
| Propagation | distance and signal speed (about 2·10⁸ m/s in fibre) | 4000 km ≈ 20 ms one way |
| Serialization | packet size ÷ link speed | 1500 bytes at 10 Mbit/s — 1.2 ms, at 1 Gbit/s — 12 µs |
| Queuing | router load | varies |
| Processing | node work | usually small |

```python
print(4_000_000 / 2e8 * 1000)          # propagation, ms (4000 km)
print(1500 * 8 / 10e6 * 1000)          # serialization at 10 Mbit/s, ms
print(1500 * 8 / 1e9 * 1e6)            # serialization at 1 Gbit/s, us
```

```text
20.0
1.2
12.0
```

Propagation cannot be sped up with a bigger link: the speed of light is finite. That is why servers are placed closer to users (CDNs are covered in the module "Load balancing, proxies and CDN").

## Bandwidth-delay product

**BDP** = bandwidth × RTT is how much data is "in flight" in the link. To fill the link, the sender must keep at least that much unacknowledged.

```python
def bdp_bytes(bandwidth_bps, rtt_s):
    return int(bandwidth_bps * rtt_s / 8)

print(bdp_bytes(1e9, 0.05))      # 1 Gbit/s, RTT 50 ms
print(bdp_bytes(100e6, 0.05))    # 100 Mbit/s, RTT 50 ms
```

```text
6250000
625000
```

With a 65535-byte window and a 50 ms RTT the maximum speed is `65535 × 8 / 0.05` ≈ 10.5 Mbit/s, however wide the link. That is why TCP enlarges the window (see [TCP and UDP](../03-tcp-and-udp/overview.en.md)).

## Best practices

- First determine what limits you: latency, bandwidth, loss or the server itself.
- Reduce the number of exchanges (batching, connection reuse), not only the data size.
- Measure the RTT rather than going by feel.

## Common mistakes

- ❌ Mixing "MB/s" and "Mbit/s" without conversion → ✅ divide bits by 8.
- ❌ Counting only the data size and forgetting headers → ✅ for small messages headers are the main share.
- ❌ Thinking layers are fully isolated → ✅ upper protocols depend on the lower ones: an HTTP message size affects the number of packets.

## Comparison with other tracks

- In [operating systems](../../../operating-systems/overview.en.md) the boundary between a program and the network is the `send`/`recv` system call, and the kernel network stack takes care of headers.
- In [system design](../../../system-design/overview.en.md) latency and bandwidth go into load estimates.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 9293: Transmission Control Protocol (MSS)](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 791: Internet Protocol (fragmentation)](https://www.rfc-editor.org/rfc/rfc791)
- [RFC 894: IP over Ethernet frames](https://www.rfc-editor.org/rfc/rfc894)

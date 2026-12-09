---
title: "TCP and UDP: advanced"
lang: en
track: networks
kind: module
doc: advanced
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TCP and UDP: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Acknowledgements and the sliding window

The sender does not wait for an acknowledgement of every segment: it keeps up to a **window** of bytes "in flight". The receiver says how much more it is ready to accept (the **receive window**, flow control). Acknowledgements are **cumulative**: `ack = N` means "I got everything up to N−1 inclusive". A simplified go-back-N model shows what happens on loss:

```python
def go_back_n(n_packets, window, lost):
    """lost: set of packet numbers whose first transmission is lost. Returns the transmission log."""
    base, log, lost = 0, [], set(lost)
    while base < n_packets:
        sent = list(range(base, min(base + window, n_packets)))
        log.append(sent)
        acked = base
        for p in sent:
            if p in lost:
                lost.discard(p)
                break
            acked = p + 1
        base = acked
    return log

print(go_back_n(6, 3, {1}))
```

```text
[[0, 1, 2], [1, 2, 3], [4, 5]]
```

Packet 1 is lost: the window advanced only up to it, and packets 1 and 2 were sent again. Real TCP is smarter: **selective acknowledgements** (SACK) report which segments have already arrived, and only the lost ones are repeated.

## The window limits speed

In one RTT the sender can transmit no more than the window: `speed ≤ window / RTT`. With a 65535-byte window and a 50 ms RTT the ceiling is about 10.5 Mbit/s, with a megabyte window about 167.8 Mbit/s:

```python
for w in (65535, 1 << 20):
    print(w, round(w * 8 / 0.05 / 1e6, 1))
```

```text
65535 10.5
1048576 167.8
```

The window field in the header is 16 bits, so for fast long links the **window scale** option is used: it multiplies the value by a power of two. The window must be at least the bandwidth-delay product (see [Layers and models](../01-layers-and-model/advanced.en.md)).

## Retransmission and the timeout

If no acknowledgement arrives within the **RTO** (retransmission timeout), the segment is sent again. The RTO is computed from measured RTTs: a smoothed value `SRTT` and a variation `RTTVAR`, `RTO = SRTT + 4·RTTVAR` (RFC 6298; the result is at least 1 second).

```python
srtt = rttvar = None
for r in (100, 120, 80, 300, 110):                # measured RTTs, ms
    if srtt is None:
        srtt, rttvar = float(r), r / 2
    else:
        rttvar = 0.75 * rttvar + 0.25 * abs(srtt - r)
        srtt = 0.875 * srtt + 0.125 * r
    print(r, round(srtt, 1), round(rttvar, 1), round(srtt + 4 * rttvar, 1))
```

```text
100 100.0 50.0 300.0
120 102.5 42.5 272.5
80 99.7 37.5 249.7
300 124.7 78.2 437.5
110 122.9 62.3 372.2
```

A jump of the RTT to 300 ms increased the variation and the computed RTO (before the lower bound is applied). Besides the timeout, a segment is repeated faster after three identical duplicate acknowledgements (**fast retransmit**).

## Connection states

Each end of a connection has a state: `LISTEN` (the server waits), `SYN_SENT` / `SYN_RECEIVED` (handshake), `ESTABLISHED` (data exchange), then on closing `FIN_WAIT`, `CLOSE_WAIT`, `LAST_ACK`, `TIME_WAIT`. Closing takes four steps: each side closes its own half separately (FIN and ACK both ways).

The side that closed first stays in `TIME_WAIT` for twice the maximum segment lifetime (60 seconds on Linux). This protects against delayed packets of the old connection. If a server handles many short connections, thousands of `TIME_WAIT` entries pile up; this is mitigated by reusing connections (keep-alive) and pooling, not by tweaking settings.

## Nagle's algorithm and delayed ACKs

**Nagle's algorithm** accumulates small writes and sends them in one segment until the previous one is acknowledged. The receiver, in turn, may **delay acknowledgements** hoping to attach them to reply data. Together they produce a pause of tens of milliseconds for "small request — small response" protocols. The `TCP_NODELAY` option cures it:

```python
import socket

s = socket.socket()
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY))
s.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY))
```

```text
0
1
```

By default Nagle is on (`0`). For interactive protocols (RPC, databases) it is usually turned off.

## UDP: boundaries and loss

UDP preserves datagram boundaries. If the read buffer is smaller than the datagram, the remainder is **discarded**:

```python
import socket

rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
addr = rx.getsockname()
tx.sendto(b"one", addr)
tx.sendto(b"two22", addr)
print(rx.recvfrom(100)[0])          # each datagram is delivered whole
print(rx.recvfrom(3)[0])            # buffer smaller than the datagram: the rest is discarded
rx.settimeout(0.2)
try:
    rx.recvfrom(100)
except socket.timeout:
    print("no more data")
```

```text
b'one'
b'two'
no more data
```

The datagram `two22` was read into a three-byte buffer: we got `two`, and `22` is lost forever.

## Reliability over UDP

If you need reliability without TCP (to avoid waiting for the handshake or queueing behind one lost packet), you implement it yourself. The simplest scheme is **stop-and-wait**: send a message, wait for the acknowledgement, resend on timeout. A model with "losses" following a given pattern:

```python
def stop_and_wait(messages, loss_pattern):
    """Send each message until its ACK arrives. loss_pattern[i] tells whether the i-th transmission is lost."""
    sent = 0
    delivered = []
    for msg in messages:
        while True:
            lost = loss_pattern[sent % len(loss_pattern)]
            sent += 1
            if not lost:
                delivered.append(msg)
                break                      # ACK received
            # lost: the timeout fires and we retransmit
    return delivered, sent

print(stop_and_wait(["a", "b", "c"], [False, True, True, False]))
```

```text
(['a', 'b', 'c'], 5)
```

Three messages were delivered in five transmissions (two losses). This approach is slow (one message per RTT); that is why real protocols (for example QUIC) use windows and selective acknowledgements.

## Best practices

- For TCP, introduce your own message boundaries: a length prefix or a delimiter.
- Set timeouts on `connect` and reads: without them a hung peer blocks the program forever.
- Reuse connections: a handshake costs an RTT, and a new connection starts with a small window.
- For UDP, limit the datagram size: to avoid fragmentation, keep it no larger than the MTU minus headers.

## Common mistakes

- ❌ Reading `recv(n)` and assuming exactly n bytes arrived → ✅ check the length and read the rest.
- ❌ Not setting a socket timeout → ✅ `settimeout` or a library-level timeout.
- ❌ Using UDP "for speed" and then writing your own TCP → ✅ first make sure TCP really gets in the way.

## Comparison with other tracks

- In [operating systems](../../../operating-systems/overview.en.md) a socket is a file descriptor, and the receive and send buffers live in the kernel.
- In [Python](../../../python/overview.en.md) sockets are used via `socket`; higher levels are `asyncio` and libraries.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md)

## Sources

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 6298: Computing TCP's Retransmission Timer](https://www.rfc-editor.org/rfc/rfc6298)
- [RFC 7323: TCP Extensions for High Performance (window scale)](https://www.rfc-editor.org/rfc/rfc7323)
- [RFC 2018: TCP Selective Acknowledgment Options](https://www.rfc-editor.org/rfc/rfc2018)
- [RFC 896: Congestion Control in IP/TCP (Nagle's algorithm)](https://www.rfc-editor.org/rfc/rfc896)

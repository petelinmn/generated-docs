---
title: "TCP and UDP: expert"
lang: en
track: networks
kind: module
doc: expert
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TCP and UDP: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

For every TCP connection the kernel keeps a state block: the four-tuple of addresses and ports, the state, the send and receive sequence numbers, windows, timers (retransmission, delayed ACK, keep-alive, TIME_WAIT), and send and receive buffers. Data from `send` goes into the send buffer; the kernel cuts it into MSS-sized segments, numbers and transmits them as long as the receive window and the congestion window allow. Received segments are laid out in sequence order; `recv` hands the program the contiguous part. Incoming connections pass through two queues: half-open handshakes (SYN) and ones ready for `accept`; the length of the second is set by the `listen(backlog)` argument.

```mermaid
stateDiagram-v2
    [*] --> LISTEN: listen
    [*] --> SYN_SENT: connect
    SYN_SENT --> ESTABLISHED: SYN-ACK / ACK
    LISTEN --> SYN_RECEIVED: SYN / SYN-ACK
    SYN_RECEIVED --> ESTABLISHED: ACK
    ESTABLISHED --> FIN_WAIT_1: close / FIN
    ESTABLISHED --> CLOSE_WAIT: FIN / ACK
    FIN_WAIT_1 --> FIN_WAIT_2: ACK
    FIN_WAIT_2 --> TIME_WAIT: FIN / ACK
    CLOSE_WAIT --> LAST_ACK: close / FIN
    LAST_ACK --> [*]: ACK
    TIME_WAIT --> [*]: 2·MSL
```

## Reference

### TCP header (20 bytes without options)

| Field | Size | Note |
|---|---|---|
| Source port, destination port | 2 + 2 bytes | |
| Sequence number | 4 bytes | number of the first byte of the segment |
| Acknowledgement number | 4 bytes | the next expected byte |
| Header length | 4 bits | in words of 4 bytes (5…15 → 20…60 bytes) |
| Flags | 8 bits | CWR, ECE, URG, ACK, PSH, RST, SYN, FIN |
| Window | 2 bytes | free space in the receiver's buffer |
| Checksum | 2 bytes | over header, data and pseudo-header |
| Urgent pointer | 2 bytes | rarely used |

### Flags

| Flag | Meaning |
|---|---|
| SYN | synchronize numbers, start of a connection |
| ACK | the acknowledgement field is valid |
| FIN | the sender has finished sending |
| RST | reset the connection (error or refusal) |
| PSH | pass data to the application without delay |
| URG | there is urgent data |
| ECE, CWR | explicit congestion notification (ECN) |

### Important TCP options

| Option | Purpose |
|---|---|
| MSS | largest segment, announced in the SYN |
| Window scale | window multiplier (up to 2¹⁴), allows a window of about 1 GiB |
| SACK | selective acknowledgements |
| Timestamps | RTT measurement and protection against old sequence numbers |
| TCP Fast Open | data already in the SYN on reconnect |

### TCP states

| State | When |
|---|---|
| LISTEN | the server waits for connections |
| SYN_SENT | the client sent a SYN |
| SYN_RECEIVED | the server got a SYN and sent a SYN-ACK |
| ESTABLISHED | the connection works |
| FIN_WAIT_1 / FIN_WAIT_2 | the closing side sent a FIN / got an ACK for it |
| CLOSE_WAIT | a FIN arrived, the program has not closed the socket yet |
| LAST_ACK | own FIN sent, waiting for the ACK |
| TIME_WAIT | the closing side waits 2·MSL |
| CLOSING | both closed simultaneously |

### UDP header (8 bytes)

| Field | Size |
|---|---|
| Source port | 2 bytes |
| Destination port | 2 bytes |
| Length (header + data) | 2 bytes |
| Checksum | 2 bytes |

The maximum data size of one datagram in IPv4 is 65507 bytes (65535 − 20 − 8), but in practice it is kept no larger than the MTU minus headers.

### Checksum and the pseudo-header

The UDP and TCP checksum covers not only its own header and data but also a **pseudo-header**: the source and destination addresses, the protocol number and the length. This protects against delivery to the wrong address.

```python
import struct

def csum(d):
    if len(d) % 2:
        d += b"\x00"
    s = sum(int.from_bytes(d[i:i + 2], "big") for i in range(0, len(d), 2))
    while s >> 16:
        s = (s & 0xFFFF) + (s >> 16)
    return ~s & 0xFFFF

src = bytes([10, 0, 0, 1])
dst = bytes([10, 0, 0, 2])
payload = b"hi"
udp_len = 8 + len(payload)
pseudo = src + dst + struct.pack("!BBH", 0, 17, udp_len)      # 17 = UDP
hdr = struct.pack("!HHHH", 5000, 53, udp_len, 0)
c = csum(pseudo + hdr + payload)
print(hex(c))
full = struct.pack("!HHHH", 5000, 53, udp_len, c) + payload
print(csum(pseudo + full))
```

```text
0x6fb1
0
```

### Socket options

| Option | Default | Purpose |
|---|---|---|
| `TCP_NODELAY` | off (Nagle's algorithm works) | send small writes immediately |
| `SO_REUSEADDR` | off | allows re-binding an address while old connections are in TIME_WAIT |
| `SO_KEEPALIVE` | off | periodic liveness checks of the connection |
| `SO_RCVBUF`, `SO_SNDBUF` | system-dependent | buffer sizes |

```python
import socket

s = socket.socket()
print(s.getsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR))
```

```text
0
```

## Gotchas

### `recv` returns less than asked

`recv(4)` may return 1, 2 or 4 bytes: TCP does not promise that boundaries coincide. The correct code reads in a loop (see the [basics](basics.en.md)).

### A UDP datagram is truncated silently

As shown in the [advanced theory](advanced.en.md), reading the datagram `b"two22"` into a 3-byte buffer returns `two`, and the rest vanishes without an error. The buffer size for UDP must be at least the maximum datagram of the protocol.

### `sendto` over UDP does not report loss

```python
import socket

s = socket.socket()
s.bind(("127.0.0.1", 0))
port = s.getsockname()[1]
s.close()
u = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
print(u.sendto(b"x", ("127.0.0.1", port)))
```

```text
1
```

The number of bytes sent is a confirmation of handing over to the kernel, not to the receiver.

### The handshake occupies the SYN queue

A flood of forged SYNs fills the queue of half-open connections, and new clients cannot connect (**SYN flood**). The defence is **SYN cookies**: the server keeps no state until the ACK arrives, encoding it in the sequence number.

### TIME_WAIT and "Address already in use"

A restarted server trying to take the same port may get an error while old connections are in `TIME_WAIT`. For a listening socket set `SO_REUSEADDR`.

## Trade-offs and alternatives

- **TCP vs UDP**: reliability and order against start-up speed and independent streams. Losing one segment in TCP delays all following data of the connection (head-of-line blocking).
- **QUIC** implements reliability, multiplexing and encryption over UDP, removing blocking between streams (covered in the HTTP/3 module).
- **SCTP** is a stream- and message-oriented alternative, rarely used outside telecommunications.
- Waiting for an acknowledgement for every small message can be reduced by batching and request pipelining.

## Interview questions

**1. How does TCP differ from UDP?**

<details><summary>Answer</summary>

TCP: a connection, a reliable ordered byte stream, flow and congestion control. UDP: independent datagrams without guarantees and without a connection.

</details>

**2. Describe the three-way handshake.**

<details><summary>Answer</summary>

SYN (client, seq = x) → SYN-ACK (server, seq = y, ack = x + 1) → ACK (client, ack = y + 1). The sides agree on initial numbers.

</details>

**3. What is the TCP window?**

<details><summary>Answer</summary>

How many bytes can be sent without acknowledgement. The receive window protects the receiver's buffer, the congestion window protects the network.

</details>

**4. How does TCP detect loss?**

<details><summary>Answer</summary>

By an RTO expiring without an acknowledgement or by three duplicate ACKs (fast retransmit); with SACK — by gaps in the acknowledged ranges.

</details>

**5. Why is TIME_WAIT needed?**

<details><summary>Answer</summary>

So that delayed packets of the old connection do not get into a new one with the same addresses and ports, and so that the last ACK can be repeated if it was lost.

</details>

**6. Why is one `send` not equal to one `recv`?**

<details><summary>Answer</summary>

TCP is a byte stream without message boundaries; the kernel may merge and split data.

</details>

**7. What does Nagle's algorithm do and when is it turned off?**

<details><summary>Answer</summary>

It accumulates small writes until an acknowledgement arrives. For interactive protocols with small requests it is turned off with `TCP_NODELAY`.

</details>

**8. (Trick) A 64 KB window and a 100 ms RTT. What maximum speed can one connection give?**

<details><summary>Answer</summary>

About `65535 × 8 / 0.1` ≈ 5.2 Mbit/s regardless of link width; window scaling is needed.

</details>

**9. (Trick) `sendto` over UDP returned a byte count. Does that mean the receiver got the data?**

<details><summary>Answer</summary>

No. The returned number is the bytes accepted by the sender's kernel; delivery is neither guaranteed nor acknowledged.

</details>

**10. What is a SYN flood and how do you defend against it?**

<details><summary>Answer</summary>

A stream of SYN packets filling the queue of half-open connections. Defences: SYN cookies, rate limiting, larger queues.

</details>

**11. How does RST differ from FIN?**

<details><summary>Answer</summary>

FIN is the orderly closing of one's own half; RST is an immediate reset (error, closed port, nonexistent connection).

</details>

**12. Why does losing one packet in TCP slow down the whole stream?**

<details><summary>Answer</summary>

Data is handed to the application only in order; until the lost segment is retransmitted, all following ones wait in the buffer (head-of-line blocking).

</details>

## Cheat sheet

- Connection = (source IP, source port, destination IP, destination port).
- TCP: SYN → SYN-ACK → ACK; closing FIN/ACK both ways; TIME_WAIT 2·MSL.
- Speed ≤ window / RTT.
- UDP: 8 bytes of header, boundaries preserved, nothing guaranteed.
- TCP is a stream: read in a loop, set timeouts.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md): sockets as descriptors

## Sources

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 768: User Datagram Protocol](https://www.rfc-editor.org/rfc/rfc768)
- [RFC 7323: TCP Extensions for High Performance](https://www.rfc-editor.org/rfc/rfc7323)
- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
- [Python: socket — constants and methods](https://docs.python.org/3/library/socket.html)

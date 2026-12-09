---
title: "Layers and models: expert"
lang: en
track: networks
kind: module
doc: expert
slug: 01-layers-and-model
part: 1
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Layers and models: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The path of data when sending: the program calls `send`, the kernel puts the data into the socket buffer, the transport layer cuts it into segments, the network layer adds an IP header and picks the next hop, the link layer adds MAC addresses and hands the frame to the network card. On intermediate routers the frame is stripped down to the packet, the packet is forwarded and repacked into a frame for the next link. The link-layer (MAC) headers change at every hop, while the sender and receiver IP addresses stay, unless network address translation (NAT) is used.

```mermaid
flowchart LR
    A[Program] --> T[Transport: segment]
    T --> N[Network: packet]
    N --> L[Link: frame]
    L --> R[Router]
    R --> L2[Link: new frame]
    L2 --> B[Receiver]
```

## Reference

### Models

| OSI | TCP/IP | What it solves |
|---|---|---|
| 7 Application | Application | meaning of the exchange |
| 6 Presentation | Application | encoding, compression, encryption |
| 5 Session | Application | session management |
| 4 Transport | Transport | ports, reliability |
| 3 Network | Network | addresses, routes |
| 2 Data link | Link | frames, MAC |
| 1 Physical | Link | signals in the medium |

### Ethernet II header

| Field | Bytes | Meaning |
|---|---|---|
| Destination MAC | 6 | |
| Source MAC | 6 | |
| EtherType | 2 | `0x0800` — IPv4, `0x86DD` — IPv6, `0x0806` — ARP |

### IPv4 header (no options, 20 bytes)

| Field | Size | Note |
|---|---|---|
| Version and IHL | 1 byte | `0x45`: version 4, header length 5 words of 4 bytes |
| DSCP/ECN | 1 byte | priority and congestion flags |
| Total length | 2 bytes | header + data |
| Identification, flags, fragment offset | 4 bytes | for fragmentation |
| TTL | 1 byte | decreased at each router |
| Protocol | 1 byte | 6 — TCP, 17 — UDP, 1 — ICMP |
| Header checksum | 2 bytes | header only |
| Source and destination addresses | 8 bytes | |

### Headers in network byte order

Multi-byte fields are sent most significant byte first (**big-endian**). In Python's `struct` the prefix `!` does this; `socket` has `htons`/`ntohs` and `htonl`/`ntohl`.

## The Internet checksum

The checksum of IPv4, TCP and UDP is the sum of 16-bit words with the carry folded back in, followed by a bitwise negation (RFC 1071).

```python
def checksum(data: bytes) -> int:
    if len(data) % 2:
        data += b"\x00"
    s = sum(int.from_bytes(data[i:i + 2], "big") for i in range(0, len(data), 2))
    while s >> 16:
        s = (s & 0xFFFF) + (s >> 16)
    return ~s & 0xFFFF

hdr = bytes.fromhex("4500003c1c4640004006" + "0000" + "ac100a63" + "ac100a0c")
c = checksum(hdr)
print(hex(c))
full = hdr[:10] + c.to_bytes(2, "big") + hdr[12:]
print(checksum(full))
```

```text
0xb1e6
0
```

Verification: recomputing the sum over the header including its checksum gives 0. The sum is weak (it does not detect swapped words), so reliability comes from the link-layer CRC and, when needed, TLS.

## Gotchas

### Byte order

```python
import struct
print(struct.pack("!I", 1).hex(), struct.pack("<I", 1).hex())
import socket
print(socket.htons(80))
```

```text
00000001 01000000
20480
```

`htons(80)` returned 20480 on a little-endian machine (x86, ARM): the bytes 0x00 0x50 were swapped. On a big-endian platform the result would be 80. Do not call `htons` twice and do not apply it to already packed bytes.

### Checksum and zero padding

```python
print(hex(checksum(b"abc")), hex(checksum(b"abc\x00")))
```

```text
0x3b9d 0x3b9d
```

Odd-length data is padded with a zero when summing, so `b"abc"` and `b"abc\x00"` give the same sum — but the real length is still transmitted separately.

### A gigabit is not a gigabyte

```python
print(125 * 0.949)
```

```text
118.625
```

A 1 Gbit/s link is 125 MB/s on the wire; after TCP, IP and Ethernet headers the useful rate is about 118.6 MB/s.

### Latency matters more than width for small exchanges

```python
print(f"{0.05 + 1000 * 8 / 1e9:.6f}")   # 1 KB over 1 Gbit/s, RTT 50 ms
```

```text
0.050008
```

Sending 1 KB over a gigabit link with a 50 ms RTT takes 0.050008 s: serialization is 8 µs of 50 008.

## Trade-offs and alternatives

- **Many layers** give independence and replaceability, but cost overhead and duplicated functions (checksums, retransmission at several layers).
- **The end-to-end principle**: reliability is checked at the ends, not at every node; that is why TCP works on top of unreliable IP.
- **QUIC** breaks the clean separation: it implements transport over UDP in user space (it is covered in the module "HTTP/2, HTTP/3 and QUIC").

## Interview questions

**1. Name the TCP/IP layers and one job of each.**

<details><summary>Answer</summary>

Link — delivery within a network; network — delivery between networks; transport — delivery to a program (ports, reliability); application — meaning of the exchange.

</details>

**2. What is encapsulation?**

<details><summary>Answer</summary>

Each layer adds its own header to the data of the layer above. The receiver strips the headers in reverse order.

</details>

**3. How do latency and bandwidth differ?**

<details><summary>Answer</summary>

Latency is the transit time; bandwidth is bits per second. For small exchanges latency matters, for large ones bandwidth.

</details>

**4. What is RTT and why does it matter?**

<details><summary>Answer</summary>

The time there and back. It sets the lower bound for every request-response exchange.

</details>

**5. What are MTU and MSS?**

<details><summary>Answer</summary>

MTU is the largest packet of a link (1500 for Ethernet). MSS is the largest amount of data in a TCP segment: the MTU minus the IP and TCP headers, i.e. 1460 for IPv4.

</details>

**6. What happens to MAC and IP addresses when passing a router?**

<details><summary>Answer</summary>

MAC addresses change at every hop, IP addresses stay (without NAT).

</details>

**7. Why does a 1 Gbit/s link not carry 1 GB/s?**

<details><summary>Answer</summary>

A gigabit is divided by 8 (125 MB/s), and headers eat about 5% more (about 118.6 MB/s with full frames).

</details>

**8. Why is there a network byte order?**

<details><summary>Answer</summary>

So that machines with different byte orders read headers the same way. Big-endian was chosen.

</details>

**9. (Trick) The link became 10× faster, yet loading a small page did not speed up. Why?**

<details><summary>Answer</summary>

Time is set by exchanges × RTT: serialization is a negligible share. You need fewer exchanges or a smaller RTT.

</details>

**10. (Trick) Is it true that OSI describes the real internet?**

<details><summary>Answer</summary>

No: the internet is built on TCP/IP, and OSI serves as a vocabulary. The session and presentation layers hardly exist separately.

</details>

**11. What is the maximum TCP speed with a 65535-byte window and a 50 ms RTT?**

<details><summary>Answer</summary>

About `65535 × 8 / 0.05` ≈ 10.5 Mbit/s, regardless of link width.

</details>

**12. Why does the Internet checksum not replace a CRC?**

<details><summary>Answer</summary>

It is weaker: it does not detect swapped 16-bit words. The link-layer CRC is more reliable against medium errors.

</details>

## Cheat sheet

- Four layers: link → network → transport → application.
- Headers: Ethernet 14, IPv4 20, TCP 20 bytes.
- MSS = MTU − 40 = 1460 (IPv4).
- Time ≈ RTT × exchanges + bits ÷ speed.
- BDP = speed × RTT.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- [Cryptography: hashes and MAC](../../../cryptography/overview.en.md) — when a sum must protect against an attacker

## Sources

- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 791: Internet Protocol](https://www.rfc-editor.org/rfc/rfc791)
- [RFC 1122: Requirements for Internet Hosts](https://www.rfc-editor.org/rfc/rfc1122)
- [Python: socket.htons](https://docs.python.org/3/library/socket.html#socket.htons)

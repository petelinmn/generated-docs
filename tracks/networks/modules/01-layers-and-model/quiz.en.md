---
title: "Quiz: layers and models"
lang: en
track: networks
kind: module
doc: quiz
slug: 01-layers-and-model
part: 1
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: layers and models

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which TCP/IP layer tells one program from another on the same machine?

- A) link
- B) network
- C) transport
- D) application

<details><summary>Answer</summary>

**C.** Programs are told apart by ports, and ports belong to the transport layer. The link layer works with MAC addresses (A), the network layer with machine IP addresses (B), the application layer defines the meaning of messages (D).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the unit of data of the link layer called?

- A) segment
- B) packet
- C) frame
- D) datagram

<details><summary>Answer</summary>

**C.** A frame. A segment is a TCP unit (A), a packet belongs to the network layer (B), a datagram is UDP's (D).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does this code print?

```python
def transfer_time(size_bytes, bandwidth_bps, rtt_s, round_trips=1):
    return round_trips * rtt_s + size_bytes * 8 / bandwidth_bps

print(f"{transfer_time(1_000_000, 100e6, 0.05):.3f}")
```

<details><summary>Answer</summary>

```text
0.130
```

0.05 s for one RTT plus 1,000,000 × 8 / 100,000,000 = 0.08 s for the transfer.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens to data when sending?

- A) each layer removes the header of the previous one
- B) each layer adds its own header
- C) data does not change until it reaches the link
- D) headers are added only at the transport layer

<details><summary>Answer</summary>

**B.** This is encapsulation. On receiving, headers are stripped instead.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is the MSS for IPv4 + TCP without options at an MTU of 1500?

- A) 1500
- B) 1480
- C) 1460
- D) 1440

<details><summary>Answer</summary>

**C.** 1500 − 20 (IP) − 20 (TCP) = 1460. 1480 is the data in an IP packet without the TCP header (B).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does this code print?

```python
for p in (1, 100, 1460):
    wire = p + 20 + 20 + 14 + 4 + 8 + 12
    print(p, wire, round(p / wire * 100, 1))
```

<details><summary>Answer</summary>

```text
1 79 1.3
100 178 56.2
1460 1538 94.9
```

The constant overhead is 78 bytes per frame, so efficiency is low for small messages.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select all correct statements

- [ ] A) Signal propagation can be sped up by increasing bandwidth
- [ ] B) Serializing 1500 bytes at 1 Gbit/s takes 12 µs
- [ ] C) BDP = bandwidth × RTT
- [ ] D) With a 65535-byte window and a 50 ms RTT, TCP speed is limited to about 10.5 Mbit/s

<details><summary>Answer</summary>

**B, C, D.** A is wrong: propagation is set by distance and the speed of light in the medium.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens to MAC and IP addresses when a packet passes a router?

- A) both change
- B) MAC changes, IP stays
- C) IP changes, MAC stays
- D) both stay

<details><summary>Answer</summary>

**B.** MAC addresses are valid within one network and are replaced at every hop. IP addresses stay unless NAT is used.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 What does this code print on a little-endian machine?

```python
import struct, socket
print(struct.pack("!I", 1).hex(), struct.pack("<I", 1).hex())
print(socket.htons(80))
```

<details><summary>Answer</summary>

```text
00000001 01000000
20480
```

`!` is network order (big-endian), `<` is little-endian. `htons(80)` swaps the bytes 0x00 0x50 into 0x50 0x00, that is 0x5000 = 20480. On a big-endian machine the result would be 80.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Find the flaw in the reasoning

"We replaced a 100 Mbit/s link with 1 Gbit/s, so a 1 KB page at a 50 ms RTT should now open 10 times faster."

<details><summary>Answer</summary>

The flaw is that time is set by the RTT, not by serialization. For 1 KB it is ≈ 0.0501 s at 100 Mbit/s and ≈ 0.050008 s at 1 Gbit/s: a difference of about 80 µs. Only fewer exchanges or a smaller RTT (for example a closer server) will help.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Open question

A page loads slowly only for users in another country. Which latency components will you check and what will you propose?

<details><summary>Key points of a good answer</summary>

- Propagation is proportional to distance and cannot be reduced by bandwidth.
- Number of exchanges × RTT: TCP and TLS handshakes, redirects, sequential requests.
- Measures: a CDN or a closer server, connection reuse, fewer exchanges, compression and caching.
- Measure, don't guess: RTT to the server, time to first byte.

</details>

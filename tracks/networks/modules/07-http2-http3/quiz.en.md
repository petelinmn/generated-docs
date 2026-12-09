---
title: "Quiz: HTTP/2, HTTP/3 and QUIC"
lang: en
track: networks
kind: module
doc: quiz
slug: 07-http2-http3
part: 4
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: HTTP/2, HTTP/3 and QUIC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is multiplexing in HTTP/2?

- A) encrypting several requests together
- B) sending frames of different streams interleaved over one connection
- C) opening several TCP connections per host
- D) compressing the response body

<details><summary>Answer</summary>

**B.** Requests and responses are cut into frames of different streams, and these go over one connection interleaved, so small responses do not wait for large ones.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does an HTTP/2 frame header consist of?

- A) length, type, flags, stream number
- B) only length and type
- C) method and address
- D) version and status code

<details><summary>Answer</summary>

**A.** Nine bytes: length (3), type (1), flags (1), the stream number with a reserved top bit (4).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import struct

header = bytes.fromhex("000008060100000000")
length = int.from_bytes(header[:3], "big")
ftype, flags, stream_id = struct.unpack("!BBI", header[3:])
print(length, ftype, flags, stream_id)
```

<details><summary>Answer</summary>

```text
8 6 1 0
```

Length 8, type 6 (`PING`), flags 1 (`ACK`), stream 0 — the connection itself.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is HPACK for?

- A) to encrypt headers
- B) to compress headers using a shared table
- C) to choose the protocol version
- D) to control the data flow

<details><summary>Answer</summary>

**B.** Repeated headers are sent as a number in the table (often one byte). Encryption is provided by TLS.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the code print?

```python
data = bytes.fromhex("7bbd")
size = 1 << (data[0] >> 6)
print(size, int.from_bytes(data[:size], "big") & ((1 << (8 * size - 2)) - 1))
```

<details><summary>Answer</summary>

```text
2 15293
```

The two top bits `01` set a length of 2 bytes and are not part of the value: `0x3bbd` = 15293.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does HTTP/2 over TCP suffer from packet loss more than HTTP/3?

- A) TCP has no retransmission
- B) TCP delivers bytes strictly in order, and a loss delays all streams
- C) HTTP/2 cannot compress headers
- D) HTTP/3 does not use encryption

<details><summary>Answer</summary>

**B.** This is head-of-line blocking at the transport level. In QUIC a loss in one stream does not delay the others.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Choose the correct statements

- [ ] A) QUIC runs over UDP
- [ ] B) In QUIC a connection is identified by the Connection ID, so migration is possible
- [ ] C) QUIC does not encrypt traffic
- [ ] D) HTTP/3 needs a fallback path over TCP

<details><summary>Answer</summary>

**A, B, D.** C is wrong: TLS 1.3 is built into QUIC, encryption is mandatory. A fallback is needed because UDP is sometimes closed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does a client learn that a server supports HTTP/3?

- A) from the domain name
- B) from the `Alt-Svc` header in an HTTP/2 response
- C) from status code 426
- D) by scanning ports

<details><summary>Answer</summary>

**B.** The server announces `Alt-Svc: h3=":443"`; the client tries QUIC and on failure stays on TCP.
→ [Basics](basics.en.md)

</details>

## 9. 🔴 How many round trips pass before the first byte of a request with TCP + TLS 1.3?

- A) 0
- B) 1
- C) 2
- D) 3

<details><summary>Answer</summary>

**C.** One round trip for the TCP handshake and one for TLS 1.3. QUIC takes one, QUIC on resumption zero.
→ [Basics](basics.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"We moved to HTTP/2, so packet loss no longer slows the page: all resources go in independent streams."

<details><summary>Answer</summary>

HTTP/2 streams are independent only at the HTTP level. They all go over one TCP connection, which delivers bytes in order, so a lost segment delays all streams until retransmission. Independence at the transport is provided by QUIC (HTTP/3).
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why is the second request with the same headers shorter than the first in HPACK?

<details><summary>Answer</summary>

Headers added to the dynamic table during the first request are sent the second time as an index (one byte, for example `be`) rather than as literals. The table is shared connection state, so both ends must process header blocks in the same order.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

After enabling HTTP/3 on a CDN, pages became slower to open for some users. What will you check?

<details><summary>Key points of the answer</summary>

- The share of requests by protocol version: are clients falling back to TCP because UDP 443 is closed (time lost on a failed attempt).
- Network restrictions on UDP and datagram size (Initial ≥ 1200 bytes, MTU).
- CPU load on clients and servers (user-space QUIC).
- Alt-Svc settings (lifetime, errors), load balancing by Connection ID.
- Comparing metrics by network type: the gain of HTTP/3 shows under loss; on a stable wired network there may be none.

</details>

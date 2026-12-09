---
title: "HTTP/2, HTTP/3 and QUIC: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 07-http2-http3
part: 3
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP/2, HTTP/3 and QUIC: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**HTTP/2** (RFC 9113) maps HTTP semantics onto streams inside one connection. A request message is a `HEADERS` frame (compressed headers, continued by `CONTINUATION` frames if needed) and `DATA` frames; the end of a message is marked by the `END_STREAM` flag. Stream numbers opened by the client are odd, and new numbers grow. The HPACK table is shared connection state, so frames with headers must be processed strictly in order.

**HTTP/3** (RFC 9114) uses QUIC streams directly: every request is a separate bidirectional QUIC stream, and multiplexing and reliability are provided by the transport. HTTP/3 frames (`HEADERS`, `DATA`, `SETTINGS`, `GOAWAY`) are much simpler than in HTTP/2. For header compression **QPACK** (RFC 9204) is used instead of HPACK: it does not require strict delivery order between streams.

**QUIC** (RFC 9000) combines the transport and TLS 1.3 (RFC 9001): cryptographic messages travel inside `CRYPTO` frames, and the handshake takes one round trip.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: Initial (ClientHello in CRYPTO)
    S-->>C: Initial (ServerHello) + Handshake (certificate, Finished)
    C->>S: Handshake (Finished) + 1-RTT: HTTP/3 request
    S-->>C: 1-RTT: HTTP/3 response
```

## Reference

### HTTP/2 frame types

| Type | Number | Purpose |
|---|---|---|
| DATA | 0 | message body |
| HEADERS | 1 | headers (HPACK-compressed) |
| PRIORITY | 2 | stream priority (priority signaling is deprecated in RFC 9113) |
| RST_STREAM | 3 | close a stream immediately |
| SETTINGS | 4 | connection parameters |
| PUSH_PROMISE | 5 | announcement of a server push |
| PING | 6 | liveness check and RTT measurement |
| GOAWAY | 7 | graceful connection shutdown |
| WINDOW_UPDATE | 8 | increase the flow-control window |
| CONTINUATION | 9 | continuation of a header block |

### Main SETTINGS parameters

| Parameter | Number | Default |
|---|---|---|
| `SETTINGS_HEADER_TABLE_SIZE` | 1 | 4096 |
| `SETTINGS_ENABLE_PUSH` | 2 | 1 |
| `SETTINGS_MAX_CONCURRENT_STREAMS` | 3 | unlimited (at least 100 recommended) |
| `SETTINGS_INITIAL_WINDOW_SIZE` | 4 | 65,535 |
| `SETTINGS_MAX_FRAME_SIZE` | 5 | 16,384 |
| `SETTINGS_MAX_HEADER_LIST_SIZE` | 6 | unlimited |

### QUIC long-header packet types

| Type | Code | Purpose |
|---|---|---|
| Initial | 0 | start of the handshake, ClientHello and ServerHello |
| 0-RTT | 1 | early data on resumption |
| Handshake | 2 | the remaining handshake messages |
| Retry | 3 | the server asks the client to repeat the Initial with a token (address validation) |

After the handshake, packets with a short header (1-RTT) are used.

### Comparison of versions

| Property | HTTP/1.1 | HTTP/2 | HTTP/3 |
|---|---|---|---|
| Transport | TCP | TCP | QUIC (UDP) |
| Format | text | binary frames | binary frames |
| Parallel requests | several connections | streams in one connection | QUIC streams |
| Header compression | none | HPACK | QPACK |
| Head-of-line blocking | at HTTP and TCP levels | at the TCP level | none between streams |
| Encryption | optional (TLS) | TLS in practice | always (TLS 1.3 inside QUIC) |
| Negotiation | — | ALPN `h2` | `Alt-Svc`, ALPN `h3` |

## Gotchas

### A lost packet hits all HTTP/2 streams

On a model with one loss and with two: HTTP/2 over TCP delays other streams, while with QUIC only the affected stream suffers:

```python
def completion(lost, in_order, rtt=100):
    """Six packets arrive one per ms (streams A, B, C round-robin); lost packets arrive rtt later."""
    stream_of = {1: "A", 2: "B", 3: "C", 4: "A", 5: "B", 6: "C"}
    arrival = {n: n + rtt if n in lost else n for n in stream_of}
    done = {}
    for n, stream in stream_of.items():
        earlier = [m for m in stream_of if m < n and (in_order or stream_of[m] == stream)]
        done[stream] = max(done.get(stream, 0), arrival[n], *(arrival[m] for m in earlier))
    return done


for lost in ({2}, {2, 5}):
    print(sorted(lost), "TCP:", completion(lost, True), "QUIC:", completion(lost, False))
```

```text
[2] TCP: {'A': 102, 'B': 102, 'C': 102} QUIC: {'A': 4, 'B': 102, 'C': 6}
[2, 5] TCP: {'A': 102, 'B': 105, 'C': 105} QUIC: {'A': 4, 'B': 105, 'C': 6}
```

Packets 2 and 5 are lost, both from stream B. With TCP stream A (packets 1 and 4) finishes only after the first retransmission (102), and C after the second (105). With QUIC, A (4) and C (6) are not affected at all, only B waits (105).

### A variable-length integer: the prefix sets the length

```python
data = bytes.fromhex("7bbd")
size = 1 << (data[0] >> 6)
print(size, int.from_bytes(data[:size], "big") & ((1 << (8 * size - 2)) - 1))
```

```text
2 15293
```

The two top bits `01` of the first byte (`0x7b`) mean a two-byte number; the length bits themselves are not part of the value, so `0x7bbd` leaves 15293, not 31677.

### Other

- The HPACK table is connection state: a lost or reordered header block breaks all the following ones, so HTTP/2 requires a strict sequence; QPACK does not need order between streams, but has to say explicitly which table entries have already been received.
- Attacks on HTTP/2: rapidly opening and resetting streams (`RST_STREAM`) overloads a server (the Rapid Reset attack, CVE-2023-44487, 2023), so servers limit the rate of stream resets.
- 0-RTT in QUIC is open to replay just like in TLS: early data is acceptable only for idempotent requests.
- QUIC packets are encrypted almost entirely, including the packet number: intermediate nodes see little, and `tcpdump` without keys shows only UDP datagrams.
- A path with a small MTU: QUIC requires the client datagram carrying the Initial to be at least 1200 bytes; networks that do not pass such datagrams break HTTP/3.

## Trade-offs and alternatives

- **HTTP/2 vs HTTP/3**: HTTP/2 is more mature and works everywhere; HTTP/3 wins under loss and network changes, but loads the CPU (user-space encryption) and does not pass everywhere.
- **gRPC** uses HTTP/2 as its transport ([RPC](../../overview.en.md)): multiplexing and streaming come "out of the box".
- **WebTransport and WebSocket over HTTP/3**: two-way exchange without head-of-line blocking.
- **Several TCP connections instead of HTTP/2**: simpler to debug, but costlier in handshakes and worse for congestion control.

## Interview questions

**1. What is new in HTTP/2 compared with HTTP/1.1?**

<details><summary>Answer</summary>

Binary frames, multiplexing of streams in one connection, HPACK header compression, flow control at the stream level. The semantics stay the same.

</details>

**2. What are a stream and a frame in HTTP/2?**

<details><summary>Answer</summary>

A stream is an independent bidirectional sequence of frames with a number (one request and response). A frame is the unit of transmission with a 9-byte header: length, type, flags, stream number.

</details>

**3. How does HPACK work and why does it speed up transfer?**

<details><summary>Answer</summary>

Both sides keep a header table (static and dynamic); a repeated header is sent as a one-byte index, new ones are added as literals, and strings can be compressed with Huffman coding.

</details>

**4. What is head-of-line blocking and does it remain in HTTP/2?**

<details><summary>Answer</summary>

A delay of all data because of one delayed part. In HTTP/2 it disappears at the HTTP level but remains at the TCP level: a lost segment holds all streams.

</details>

**5. How does QUIC differ from "TCP over UDP"?**

<details><summary>Answer</summary>

QUIC has built-in reliable delivery, independent streams, flow and congestion control, TLS 1.3 and the Connection ID with migration. It is a transport of its own, not a TCP tunnel.

</details>

**6. How many RTTs are needed before the first request in TCP + TLS 1.3, QUIC and QUIC 0-RTT?**

<details><summary>Answer</summary>

TCP + TLS 1.3 — 2 RTT (1 for TCP, 1 for TLS), QUIC — 1 RTT, QUIC 0-RTT on resumption — 0 RTT (data goes with the first packet).

</details>

**7. What is the Connection ID for?**

<details><summary>Answer</summary>

It identifies a connection independently of the client's address and port: it allows migration when the network changes and helps load balancers direct packets to the right server.

</details>

**8. (Tricky) HTTP/3 was enabled, but almost all traffic still goes over HTTP/2. Why?**

<details><summary>Answer</summary>

The client learns about h3 from `Alt-Svc` only after the first HTTP/2 response, and UDP 443 may be closed or restricted by the network; then the client returns to TCP. Available UDP and monitoring of version shares are needed.

</details>

**9. (Tricky) Why does the number 0x7bbd in QUIC equal 15293 and not 31677?**

<details><summary>Answer</summary>

The two top bits of the first byte (`01`) encode the length (2 bytes) and are not part of the value; the value is the remaining 14 bits: `0x3bbd` = 15293.

</details>

**10. What is server push and why was it abandoned?**

<details><summary>Answer</summary>

The server sends in advance resources the client has not yet requested (`PUSH_PROMISE`). In practice it often sent what was already in the cache and fit poorly with priorities, so browsers removed it or do not use it.

</details>

**11. How does a client learn that a server supports HTTP/3?**

<details><summary>Answer</summary>

From the `Alt-Svc` header in an HTTP/2 response (or a DNS record of type HTTPS); then it tries QUIC on UDP 443 and on failure stays on TCP.

</details>

**12. Why should 0-RTT be allowed only for safe requests?**

<details><summary>Answer</summary>

Early data can be recorded and replayed: the server cannot tell a replay from the original. Repeating a `POST` may perform the action twice.

</details>

## Cheat sheet

- An HTTP/2 frame: a 9-byte header (length 3, type 1, flags 1, stream 4); stream 0 is the connection; client streams are odd.
- HPACK: an index from the static or dynamic table = 1 byte; the table is shared connection state.
- HTTP/2 over TCP: head-of-line blocking on loss; HTTP/3 over QUIC: independent streams.
- QUIC: 1-RTT (0-RTT on resumption), TLS 1.3 inside, Connection ID, migration; the client datagram with an Initial ≥ 1200 bytes.
- The version is negotiated: ALPN `h2` and `Alt-Svc` for `h3`; a TCP fallback is always needed.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [HTTP](../05-http/overview.en.md), [TLS and certificates](../06-tls/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
- [RFC 9000: QUIC](https://www.rfc-editor.org/rfc/rfc9000)
- [RFC 9001: Using TLS to Secure QUIC](https://www.rfc-editor.org/rfc/rfc9001)
- [RFC 9204: QPACK](https://www.rfc-editor.org/rfc/rfc9204)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541)

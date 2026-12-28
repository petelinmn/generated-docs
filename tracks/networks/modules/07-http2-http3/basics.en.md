---
title: "HTTP/2, HTTP/3 and QUIC: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 07-http2-http3
part: 1
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-28
---

# HTTP/2, HTTP/3 and QUIC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../05-http/overview.en.md), [TLS and certificates](../06-tls/overview.en.md) · **Time:** ~2 h

## What this module is about

[Module 05](../05-http/basics.en.md) showed HTTP/1.1, where responses go in turn, and [module 03](../03-tcp-and-udp/basics.en.md) and [module 06](../06-tls/basics.en.md) the price of a connection. HTTP/2 and HTTP/3 solve the task “many small requests” differently. By the end of the module the reader can:

- explain multiplexing and the streams of HTTP/2;
- describe frames and header compression (HPACK);
- explain how HTTP/3 on QUIC differs and which blocking it removes;
- understand how a client chooses a version.

## The model: one road against a multi-lane road

In HTTP/1.1 the requests on a connection go in turn, like cars in one lane: a slow response delays the following ones. Browsers opened six connections per host — six “roads”, each needing handshakes. **HTTP/2** splits one connection into **streams**: requests and responses are cut into **frames** which interleave on one TCP connection (**multiplexing**), and headers are compressed (**HPACK**). But under HTTP/2 lies one TCP byte stream: a packet loss stops all streams (**head-of-line blocking** at the TCP level). **HTTP/3** moves streams to **QUIC** — a transport over UDP where each stream is delivered independently and encryption (TLS 1.3) is built into the handshake. The version is chosen when the connection is set up: HTTP/2 through ALPN in TLS ([module 06](../06-tls/basics.en.md)), HTTP/3 through the `Alt-Svc` header.

```mermaid
flowchart LR
  subgraph H1["HTTP/1.1"]
    A1["connection 1: request, request, ..."]
    A2["connection 2: request, request, ..."]
  end
  subgraph H2["HTTP/2"]
    B["one TCP: streams 1..20 as frames"]
  end
  subgraph H3["HTTP/3"]
    C["one QUIC: independent streams 1..20"]
  end
```

## Why it matters

A modern page consists of dozens of resources. [HTTP/1.1](../05-http/basics.en.md) answers requests in queue order: a slow response delays the next ones, and to get around this browsers open several connections per host, each spending time on the [handshake](../03-tcp-and-udp/overview.en.md) and [TLS](../06-tls/overview.en.md). HTTP/2 and HTTP/3 remove this limitation and save connection setup time.

## Multiplexing

In HTTP/2 every request and response is a **stream** with its own number; a stream's data is cut into **frames**, and frames of different streams travel over one connection interleaved. A model with three resources: a large, a medium and a small one. Time is measured by the number of frames sent:

Sizes in frames: `big.js` is 6, `small.css` 2, `icon.png` 1.

| Order on the connection | Frames in turn | `big.js` done at frame | `small.css` | `icon.png` |
|---|---|---|---|---|
| HTTP/1.1: responses one after another | b b b b b b s s i | 6 | 8 | 9 |
| HTTP/2: frames of streams interleaved | b s i b s b b b b | 9 | 5 | 3 |

In HTTP/1.1 the small icon waits for the other two to finish and arrives last (9), in HTTP/2 it arrives third (3). The total transfer time does not change, but small responses no longer wait for large ones.

## HTTP/2 frames

HTTP/2 is a binary protocol. The client starts the connection with a fixed preface string, then the parties exchange frames. Every frame has a 9-byte header: the payload length (3 bytes), the type (1), flags (1) and the stream number (4 bytes, the top bit reserved). Stream number 0 is the connection itself.

```python
import struct

PREFACE = b"PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"           # the client sends this first on every HTTP/2 connection
FRAME_TYPES = {0: "DATA", 1: "HEADERS", 3: "RST_STREAM", 4: "SETTINGS", 6: "PING", 7: "GOAWAY", 8: "WINDOW_UPDATE"}

def pack_frame(ftype, flags, stream_id, payload=b""):
    # 24-bit length, 8-bit type, 8-bit flags, 1 reserved bit + 31-bit stream id
    return len(payload).to_bytes(3, "big") + struct.pack("!BBI", ftype, flags, stream_id) + payload

def parse_frames(data):
    pos, frames = 0, []
    while pos < len(data):
        length = int.from_bytes(data[pos:pos + 3], "big")
        ftype, flags, stream_id = struct.unpack("!BBI", data[pos + 3:pos + 9])
        frames.append((FRAME_TYPES.get(ftype, ftype), flags, stream_id & 0x7FFFFFFF, data[pos + 9:pos + 9 + length]))
        pos += 9 + length
    return frames

settings = struct.pack("!HI", 0x3, 100)                 # SETTINGS_MAX_CONCURRENT_STREAMS = 100
wire = (pack_frame(4, 0, 0, settings)                    # SETTINGS (stream 0 = the connection itself)
        + pack_frame(1, 0x4, 1, b"\x82\x84\x87")         # HEADERS on stream 1, END_HEADERS flag
        + pack_frame(0, 0x1, 1, b"hello"))               # DATA on stream 1, END_STREAM flag
print(len(PREFACE), wire[:9].hex())
for frame in parse_frames(wire):
    print(frame)
```

```text
24 000006040000000000
('SETTINGS', 0, 0, b'\x00\x03\x00\x00\x00d')
('HEADERS', 4, 1, b'\x82\x84\x87')
('DATA', 1, 1, b'hello')
```

In the example: a `SETTINGS` frame on stream 0 sets `MAX_CONCURRENT_STREAMS=100`; `HEADERS` on stream 1 carries compressed headers (flag `0x4` — "headers are finished"); `DATA` with flag `0x1` ends the stream. Client requests use odd stream numbers.

## Header compression (HPACK)

Request headers hardly change from request to request (`User-Agent`, `Cookie`). HPACK keeps on both sides a table of headers already seen: a repeated header is written as a number from the table. Frequent standard headers already sit in a static table. A simplified encoder without Huffman coding:

```python
STATIC = {2: (":method", "GET"), 4: (":path", "/"), 7: (":scheme", "https")}   # a few static table entries

class Encoder:
    """Minimal HPACK encoder without Huffman coding: static-table hits, literals, a dynamic table."""

    def __init__(self):
        self.dynamic = []                                   # newest entry has index 62

    def _index_of(self, header):
        for i, h in STATIC.items():
            if h == header:
                return i
        if header in self.dynamic:
            return 62 + self.dynamic[::-1].index(header)
        return None

    def encode(self, headers):
        out = b""
        for name, value in headers:
            idx = self._index_of((name, value))
            if idx:
                out += bytes([0x80 | idx])                  # indexed header field: a single byte
            else:                                           # literal with incremental indexing, new name
                out += b"\x40" + bytes([len(name)]) + name.encode() + bytes([len(value)]) + value.encode()
                self.dynamic.append((name, value))
        return out

enc = Encoder()
request = [(":method", "GET"), (":path", "/"), (":scheme", "https"), ("custom-key", "custom-header")]
first, second = enc.encode(request), enc.encode(request)
print(first.hex())
rfc_literal = bytes.fromhex("400a637573746f6d2d6b65790d637573746f6d2d686561646572")   # RFC 7541, appendix C.2.1
print(first[3:] == rfc_literal, len(first), len(second), second.hex())
```

```text
828487400a637573746f6d2d6b65790d637573746f6d2d686561646572
True 29 4 828487be
```

The first request took 29 bytes: three headers from the static table — one byte each (`82 84 87`), while the new `custom-key` is a literal that is added to the dynamic table (these bytes match the example from RFC 7541). The second request is 4 bytes: the fourth header is now a reference too (`be`).

## The idea of HTTP/3 and QUIC

HTTP/2 multiplexing runs into TCP: it is one ordered byte stream, and a lost segment delays everything after it, even data of other streams ([more in the advanced theory](advanced.en.md)). HTTP/3 works over **QUIC** — a UDP-based protocol in which streams are independent, TLS 1.3 encryption is built in, and a connection is identified by an identifier rather than an address–port pair.

How many round trips (RTT) pass before the first byte of a request can be sent:

| Stack | RTT before the request | At RTT 80 ms |
|---|---|---|
| TCP + TLS 1.2 | 3 | 240 ms |
| TCP + TLS 1.3 | 2 | 160 ms |
| QUIC | 1 | 80 ms |
| QUIC 0-RTT (resumption) | 0 | 0 ms |

TCP with TLS 1.3 spends two round trips, QUIC one (transport and encryption are agreed together), and on session resumption data can be sent immediately (0-RTT, with the replay caveats, see [TLS](../06-tls/advanced.en.md)).

## How the client picks a version

The HTTP version is negotiated through [ALPN](../06-tls/advanced.en.md) (`h2`, `http/1.1`) in the TLS handshake. For HTTP/3 the server announces availability with the header `Alt-Svc: h3=":443"`, and next time the client tries QUIC; if UDP is unavailable it stays on HTTP/2 or HTTP/1.1.

## Beginner mistakes

- ❌ Thinking HTTP/2 speeds up every page → ✅ the gain is where there are many parallel requests; one large file will not get faster.
- ❌ Keeping HTTP/1.1 workarounds (bundling files, many domains) without checking → ✅ with multiplexing they often hurt.
- ❌ Thinking QUIC is "just fast UDP" → ✅ it has its own reliability, flow control and congestion control.
- ❌ Opening only UDP 443 for HTTP/3 and closing TCP 443 → ✅ a fallback path over TCP is needed.

## Input data of the scenario

All time values are model milliseconds; losses, the congestion window and bandwidth are not accounted for in the model ([module 10](../10-congestion-control/basics.en.md)).

## A scenario: loading a page of 20 resources over HTTP/1.1, HTTP/2 and HTTP/3

A page consists of 20 small resources; RTT is 50 ms, transferring one resource takes 1 ms. The model counts the completion time of each resource for different protocol versions: HTTP/1.1 (six connections, requests in turn in each), HTTP/2 (one connection, all requests at once), HTTP/3 (one QUIC connection, with and without 0-RTT resumption). Then one packet of resource 7 is lost. This is an arithmetic model without a network: it shows orders of magnitude and the mechanism but does not replace measurements.

The calculation model: RTT 50 ms, 20 small resources taking 1 ms of transfer each. TCP with TLS 1.3 spends 2 RTT on setup, QUIC 1. In HTTP/1.1 each connection serves its requests one after another; in HTTP/2 and HTTP/3 all requests are sent at once over one connection. In the loss experiment one packet of resource 7 is lost and the retransmission costs one RTT.

| Variant | Page | Average resource |
|---|---|---|
| HTTP/1.1, 6 connections | 304 ms | 212.2 ms |
| HTTP/1.1, 1 connection | 1120 ms | 635.5 ms |
| HTTP/2, one TCP connection | 170 ms | 160.5 ms |
| HTTP/3, one QUIC connection | 120 ms | 110.5 ms |
| HTTP/3, 0-RTT resumption | 70 ms | 60.5 ms |
| **packet loss:** HTTP/2 (TCP holds everything behind) | 220 ms | 193.0 ms |
| **packet loss:** HTTP/3 (only stream 7 waits) | 158 ms | 113.0 ms |

### Walkthrough

- HTTP/1.1 with six connections loads the page in 304 ms: 100 ms to set up TCP and TLS and four “waves” of 51 ms because 20 requests are divided among 6 connections. With one connection the requests go strictly in turn: 1120 ms.
- HTTP/2 sends all requests at once over one connection: 100 + 50 + 20 = 170 ms. The gain is in the absence of queues and in one handshake instead of six.
- HTTP/3 saves one more exchange because QUIC combines the transport and the cryptographic handshake: 120 ms; with resumption and data in the first packet (0-RTT) — 70 ms.
- Loss of one packet of resource 7: in HTTP/2 all data behind it in the one TCP stream waits for the retransmission, and all resources 7–19 get +50 ms (page — 220 ms, average — 193 ms). In HTTP/3 the streams are independent: only resource 7 waits (page — 158 ms, average — 113 ms). This is head-of-line blocking at the transport level, which HTTP/3 removes.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a page with dozens of resources | HTTP/2 or HTTP/3 | HTTP/1.1 with six connections |
| lossy networks, mobile clients | HTTP/3: a loss does not block neighbouring streams | HTTP/2 over TCP |
| many repeated connections | HTTP/3 with 0-RTT, long-lived connections | a handshake for every request |
| a simple internal service, debugging with curl | HTTP/1.1 | HTTP/2: harder to read by hand |
| large downloads of one file | any version, the channel and [congestion control](../10-congestion-control/overview.en.md) decide | expecting a speed-up from the version |
| service-to-service RPC | HTTP/2 (gRPC, [module 09](../09-realtime-and-rpc/overview.en.md)) | text HTTP/1.1 |

Comparison with analogues: HTTP/2 keeps the semantics of HTTP/1.1 (methods, statuses, headers) and changes only the way of transfer, so the application hardly changes. Old tricks under HTTP/1.1 — file concatenation, sharded domains — lose meaning under HTTP/2 and sometimes hurt. QUIC works in user space, so it evolves faster but loads the processor more, and network devices sometimes block UDP, so the client keeps a fallback path over TCP. Balancers and CDNs ([module 11](../11-load-balancing-and-cdn/overview.en.md)) usually terminate HTTP/3 at the edge.

## Try it yourself

1. Set `RTT = 20`. What is the page time in HTTP/2 and in HTTP/1.1 with six connections?
2. Allow HTTP/1.1 twenty connections. What is the page time and why is that not enough in practice?
3. Let the last resource (index 19) be lost. How do the page time and the average change in HTTP/2?

<details>
<summary>Answers</summary>

1. HTTP/2: 40 + 20 + 20 = 80 ms; HTTP/1.1: 40 + 4 · 21 = 124 ms. As RTT decreases the gain from multiplexing remains but absolute numbers fall.
2. 100 + 51 = 151 ms: everything in parallel. But twenty connections are twenty TLS handshakes and load on the server, and browsers limit the number of connections per host.
3. Only the last resource itself waits (+50 ms): the page is 220 ms, as before, and the average about 163 ms instead of 193. A loss of early packets hurts more than of late ones because more streams follow them.

</details>

## Summary

- HTTP/2 multiplexes streams over one connection and compresses headers; the semantics of HTTP stay the same.
- One TCP connection under HTTP/2 means that a packet loss blocks all streams.
- HTTP/3 uses QUIC: streams are independent, the handshake is combined with TLS 1.3, 0-RTT is possible.
- The version is chosen when the connection is set up: ALPN for HTTP/2, `Alt-Svc` for HTTP/3.
- The gain is greatest for pages with many small resources and for lossy networks.

**Next:** how to open two-way communication and call functions remotely — WebSocket, SSE and RPC — is in [module 09](../09-realtime-and-rpc/basics.en.md); before that comes the application interface of sockets in [module 08](../08-sockets/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [TLS and certificates](../06-tls/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
- [RFC 9000: QUIC](https://www.rfc-editor.org/rfc/rfc9000)
- [RFC 7838: Alt-Svc](https://www.rfc-editor.org/rfc/rfc7838)

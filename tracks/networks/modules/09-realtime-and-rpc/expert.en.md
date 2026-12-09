---
title: "Real-time communication and RPC: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 09-realtime-and-rpc
part: 3
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Real-time communication and RPC: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Preparation

The gotcha examples use the WebSocket frames from the [basics](basics.en.md) and the `varint` function:

```python
import base64
import hashlib
import struct

TEXT, BINARY, CLOSE, PING, PONG = 0x1, 0x2, 0x8, 0x9, 0xA

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


def encode_frame(opcode, payload, mask_key=None, fin=True):
    head = bytearray([(0x80 if fin else 0) | opcode])
    mask_bit = 0x80 if mask_key else 0
    n = len(payload)
    if n < 126:
        head.append(mask_bit | n)
    elif n < 65536:
        head.append(mask_bit | 126)
        head += struct.pack("!H", n)
    else:
        head.append(mask_bit | 127)
        head += struct.pack("!Q", n)
    if mask_key:
        head += mask_key
        payload = bytes(b ^ mask_key[i % 4] for i, b in enumerate(payload))
    return bytes(head) + payload


def decode_frame(data):
    """Return (fin, opcode, payload, rest)."""
    fin, opcode = bool(data[0] & 0x80), data[0] & 0x0F
    masked, n, pos = bool(data[1] & 0x80), data[1] & 0x7F, 2
    if n == 126:
        (n,) = struct.unpack("!H", data[2:4])
        pos = 4
    elif n == 127:
        (n,) = struct.unpack("!Q", data[2:10])
        pos = 10
    key = None
    if masked:
        key, pos = data[pos:pos + 4], pos + 4
    payload = data[pos:pos + n]
    if key:
        payload = bytes(b ^ key[i % 4] for i, b in enumerate(payload))
    return fin, opcode, payload, data[pos + n:]


```

```python
import struct


def varint(n):
    out = bytearray()
    while True:
        byte = n & 0x7F
        n >>= 7
        out.append(byte | (0x80 if n else 0))
        if not n:
            return bytes(out)
```

## Under the hood

- **Why the mask.** Masking client frames protects not against eavesdropping but against attacks on transparent proxies and caches: it stops a script in a browser from forming bytes that a proxy could take for an HTTP request. The mask key is random and sent in the frame itself, so this is not encryption; for confidentiality you need [TLS](../06-tls/overview.en.md) (`wss://`).
- **One TCP — one WebSocket (in HTTP/1.1).** After the upgrade the connection is occupied. On top of [HTTP/2](../07-http2-http3/overview.en.md) WebSocket works through the extended `CONNECT` (RFC 8441): one HTTP/2 stream becomes a WebSocket channel.
- **Compression.** The `permessage-deflate` extension (RFC 7692) compresses messages and is negotiated in the handshake with the `Sec-WebSocket-Extensions` header; the price is memory per connection and the risk of compression attacks if secrets are mixed with attacker data.
- **Cross-site hijacking** (CSWSH): a browser sends cookies with a WebSocket request, and the same-origin policy does not apply to it; so the server must check the `Origin` header and not rely on cookies alone.
- **SSE in the browser.** The `EventSource` interface reconnects itself and supplies `Last-Event-ID`, but supports only `GET` and does not let you set headers; over HTTP/1.1 the number of simultaneous connections to one host is limited by the browser (several tabs may hit the limit), while on HTTP/2 streams are multiplexed.
- **Protocol Buffers: wire types.** `0` — varint, `1` — 64 bits, `2` — length + bytes (strings, nested messages, `bytes`, packed lists), `5` — 32 bits. A decoder skips unknown fields by type, so a schema evolves without breaking old clients.

## Reference

### WebSocket opcodes

| Code | Meaning | Notes |
|---|---|---|
| `0x0` | continuation | a fragment of a message started earlier |
| `0x1` | text | data must be valid UTF-8 |
| `0x2` | binary data | any bytes |
| `0x8` | close | first 2 bytes are the code, then reason text |
| `0x9` / `0xA` | ping / pong | data up to 125 bytes; pong repeats the ping's data |

### Close codes

| Code | Meaning |
|---|---|
| 1000 | normal closure |
| 1001 | a side is going away (page closed, server restarting) |
| 1002 | protocol violation |
| 1003 | unsupported data type |
| 1006 | connection dropped without a close frame (a local indication, never sent over the network) |
| 1007 | data does not match the message type (invalid UTF-8) |
| 1008 | policy violated |
| 1009 | message too big |
| 1011 | internal server error |

### SSE fields

| Field | Purpose |
|---|---|
| `data` | data; several lines are joined with `\n` |
| `event` | event type name (`message` by default) |
| `id` | identifier; the client returns it in `Last-Event-ID` |
| `retry` | pause before reconnecting, in milliseconds |
| `:` comment | ignored; used as a keep-alive |

### gRPC status codes

| Code | Name | Typical meaning |
|---|---|---|
| 0 | `OK` | success |
| 1 | `CANCELLED` | the call was cancelled by the client |
| 2 | `UNKNOWN` | unknown error |
| 3 | `INVALID_ARGUMENT` | invalid arguments |
| 4 | `DEADLINE_EXCEEDED` | the deadline expired |
| 5 | `NOT_FOUND` | resource not found |
| 6 | `ALREADY_EXISTS` | already exists |
| 7 | `PERMISSION_DENIED` | no permission |
| 8 | `RESOURCE_EXHAUSTED` | quota or resource exhausted |
| 9 | `FAILED_PRECONDITION` | the system is not in the right state |
| 10 | `ABORTED` | a conflict (for example of transactions) |
| 11 | `OUT_OF_RANGE` | outside the allowed range |
| 12 | `UNIMPLEMENTED` | method not implemented |
| 13 | `INTERNAL` | internal error |
| 14 | `UNAVAILABLE` | service temporarily unavailable (may retry) |
| 15 | `DATA_LOSS` | data loss or corruption |
| 16 | `UNAUTHENTICATED` | not authenticated |

## Gotchas

### An unmasked client frame

```python
# the same 5-byte text sent without a mask: servers must reject it (RFC 6455, section 5.1)
frame = encode_frame(TEXT, b"hello")
print("masked bit set:", bool(frame[1] & 0x80))

# masking is XOR with a 4-byte key, so applying it twice returns the original
key = b"\xde\xad\xbe\xef"
data = b"secret payload"
once = bytes(b ^ key[i % 4] for i, b in enumerate(data))
twice = bytes(b ^ key[i % 4] for i, b in enumerate(once))
print(once != data, twice == data)
```

```text
masked bit set: False
True True
```

A server that receives an unmasked frame from a client must close the connection. The mask is an XOR with the key, so applying it twice returns the original data: the same code masks and unmasks.

### A text frame with invalid UTF-8

```python
# a WebSocket text frame must carry valid UTF-8; binary frames may carry anything
payload = b"caf\xe9"                # Latin-1 bytes, not UTF-8
try:
    payload.decode("utf-8")
except UnicodeDecodeError as exc:
    print("invalid text frame ->", exc.reason, "-> close with code 1007")
print(payload.decode("latin-1"))
```

```text
invalid text frame -> unexpected end of data -> close with code 1007
café
```

Only UTF-8 is valid in a text frame; otherwise the receiver closes the connection with code `1007`. For arbitrary bytes use a binary frame.

### Negative numbers in varint

```python
# a negative int32/int64 is sent as a 64-bit two's complement number: always 10 bytes
print(len(varint(-1 & 0xFFFFFFFFFFFFFFFF)), len(varint(1)))


def zigzag(n):                      # what sint32/sint64 fields do: small magnitudes stay small
    return (n << 1) ^ (n >> 63)


print(len(varint(zigzag(-1))), zigzag(-1), zigzag(1))
```

```text
10 1
1 1 2
```

A negative `int32` or `int64` takes 10 bytes (64-bit two's complement), while `sint32`/`sint64` with zigzag encoding keep numbers of small magnitude short. Choose the field type knowing whether values will be negative.

### Other

- An SSE event without a final blank line is not delivered: a drop in the middle of an event loses it entirely.
- A `101` reply does not mean everything is fine from here on: a proxy may cut a "silent" connection, and without a heartbeat you learn about it only when you send.
- `ping` and `close` are control frames: their data is limited to 125 bytes and they are not fragmented.
- The `id` field in SSE is kept for following events: if the server does not send it again, the client considers the last received one still current.
- Code `1006` is never transmitted over the network: it is a local mark for "dropped without close".
- A gRPC deadline is passed to the server and to nested calls; a server that ignores it keeps working in vain after the client has left.

## Trade-offs and alternatives

- **WebSocket vs SSE.** SSE is simpler, works through ordinary proxies and reconnects itself, but only goes from server to client and only as text. WebSocket is two-way and binary, but you write reconnection, heartbeat and state yourself.
- **WebSocket vs gRPC streaming.** gRPC gives a contract and code generation, but from a browser it needs gRPC-Web and a proxy; WebSocket works in a browser directly.
- **REST vs gRPC.** REST is clearer, easier to debug and caches better; gRPC is more compact and stricter about the contract.
- **Polling vs push.** If events are rare or there are very many clients, polling with caching on a CDN is sometimes cheaper than a million long-lived connections.

## Interview questions

**1. How does WebSocket differ from HTTP?**

<details><summary>Answer</summary>

HTTP is "request — response" initiated by the client. After an HTTP handshake (`101 Switching Protocols`) WebSocket turns the connection into a two-way channel of frames where either side sends data at any moment.

</details>

**2. How does the WebSocket handshake work and why `Sec-WebSocket-Accept`?**

<details><summary>Answer</summary>

The client sends `Upgrade: websocket` and a random `Sec-WebSocket-Key`. The server returns the base64 of the SHA-1 of the key concatenated with a constant from the standard. This lets the client make sure a server that understands WebSocket answered, not a cache or a random HTTP server.

</details>

**3. Why does the client mask frames?**

<details><summary>Answer</summary>

So a malicious script cannot choose bytes that a transparent proxy would take for an HTTP request (cache poisoning). It is not encryption: the key is sent in the frame.

</details>

**4. How does SSE differ from WebSocket and when do you choose it?**

<details><summary>Answer</summary>

SSE is a one-way text stream from the server over plain HTTP with automatic reconnection and `Last-Event-ID`. You choose it when the client only needs to listen (notifications, progress, feeds).

</details>

**5. How does SSE help continue a stream after a drop?**

<details><summary>Answer</summary>

The server marks events with an `id` field, and on reconnecting the client sends the `Last-Event-ID` header; the server continues from the right place.

</details>

**6. How do you check that a WebSocket connection is alive?**

<details><summary>Answer</summary>

Send a ping periodically and wait for a pong with a timeout; for SSE, send `: keep-alive` comments. TCP itself does not notice a vanished peer.

</details>

**7. What is a varint?**

<details><summary>Answer</summary>

A variable-length integer encoding: 7 bits of data per byte, the high bit marks continuation. Small numbers take 1 byte, for example `150` is encoded as `96 01`.

</details>

**8. (Trick) Why does an `int32` with the value `-1` take 10 bytes in Protocol Buffers?**

<details><summary>Answer</summary>

Negative numbers are extended to 64 bits in two's complement, and all the high one-bits give a 10-byte varint. For often-negative values use `sint32`/`sint64` with zigzag encoding.

</details>

**9. (Trick) A client sent an unmasked text frame over WebSocket and the server closed the connection. Is that a server bug?**

<details><summary>Answer</summary>

No: a client must mask all frames, and a server must close the connection on receiving an unmasked one.

</details>

**10. Why does RPC need a request identifier and what does multiplexing give?**

<details><summary>Answer</summary>

The identifier ties a reply to a request, so replies may arrive in any order and one connection carries many simultaneous calls; a slow call does not block a fast one.

</details>

**11. Why can't you automatically retry any RPC call after a timeout?**

<details><summary>Answer</summary>

A timeout does not mean the server did not execute the operation: the reply may have been lost. Retrying a non-idempotent operation (a payment, creating an order) will execute it twice. You need idempotent calls or an idempotency key.

</details>

**12. How do you scale a WebSocket chat across several servers?**

<details><summary>Answer</summary>

A connection lives on one server, so broadcasting goes through a shared bus (Redis pub/sub, a message broker): each server subscribes to it and forwards messages to its own clients. The load balancer must support long-lived connections.

</details>

## Cheat sheet

- Server writes first: polling → long polling → SSE (server only) → WebSocket (both ways).
- WebSocket: `GET` + `Upgrade` → `101` + `Sec-WebSocket-Accept`; frames: FIN, opcode, mask, length (7 bits / 2 / 8 bytes); the client masks.
- Ping → pong with the same data; close with a code, a second close in reply; `1000` is the norm.
- SSE: `data`, `event`, `id`, `retry`; an event ends with a blank line; `Last-Event-ID`.
- RPC: request `id`, deadlines, retry only idempotent calls; gRPC = HTTP/2 + Protocol Buffers (varint, length prefix of 1+4 bytes).

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [HTTP](../05-http/overview.en.md), [TLS](../06-tls/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md), [socket programming](../08-sockets/overview.en.md)

## Sources

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [RFC 8441: Bootstrapping WebSockets with HTTP/2](https://www.rfc-editor.org/rfc/rfc8441)
- [RFC 7692: Compression Extensions for WebSocket](https://www.rfc-editor.org/rfc/rfc7692)
- [WHATWG HTML: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)

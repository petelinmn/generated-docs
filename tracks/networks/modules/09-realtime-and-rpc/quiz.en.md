---
title: "Quiz: real-time communication and RPC"
lang: en
track: networks
kind: module
doc: quiz
slug: 09-realtime-and-rpc
part: 4
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: real-time communication and RPC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

Helper code for the questions with code (from the [basics](basics.en.md) and the [advanced theory](advanced.en.md)):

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
def parse_sse(text):
    """Yield events from a text/event-stream body; an event ends at a blank line."""
    event, data, last_id = "message", [], None
    for line in text.split("\n"):
        if line == "":
            if data:                                   # blank line dispatches the event
                yield {"event": event, "data": "\n".join(data), "id": last_id}
            event, data = "message", []
        elif line.startswith(":"):
            continue                                   # comment, often used as keep-alive
        else:
            field, _, value = line.partition(":")
            value = value[1:] if value.startswith(" ") else value
            if field == "data":
                data.append(value)
            elif field == "event":
                event = value
            elif field == "id":
                last_id = value                        # stays for later events
    # an event without a final blank line is NOT dispatched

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

## 1. 🟢 Which way fits if the client only needs to receive notifications from the server?

- A) WebSocket, because it is the fastest
- B) SSE: a one-way stream over plain HTTP with auto-reconnect
- C) a UDP socket in the browser
- D) polling every millisecond

<details><summary>Answer</summary>

**B.** SSE is simpler than WebSocket for "just listen": reconnection and `Last-Event-ID` are already built in. Polling every millisecond is wasteful.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 With what reply does a server agree to WebSocket?

- A) `200 OK` with the body `websocket`
- B) `101 Switching Protocols` with a `Sec-WebSocket-Accept` header
- C) `301 Moved Permanently`
- D) `426 Upgrade Required`

<details><summary>Answer</summary>

**B.** `Sec-WebSocket-Accept` is computed from the client's key, and after the 101 reply the connection switches to WebSocket frames.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What must a WebSocket client do with the frames it sends?

- A) encrypt them with the server's key
- B) mask them with a 4-byte key
- C) compress them with gzip
- D) split them into 125-byte frames

<details><summary>Answer</summary>

**B.** Masking is mandatory for the client (the server does not mask its frames). It is not encryption.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 When is an SSE event considered delivered?

- A) as soon as a `data:` line is sent
- B) when a blank line arrives after its fields
- C) when an `id` arrives
- D) when the connection is closed

<details><summary>Answer</summary>

**B.** A blank line finishes the event; an event without it is not dispatched.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What will the code print?

```python
print(list(parse_sse("data: a\n\ndata: b\ndata: c\n\ndata: d")))
```

<details><summary>Answer</summary>

```text
[{'event': 'message', 'data': 'a', 'id': None}, {'event': 'message', 'data': 'b\nc', 'id': None}]
```

The two `data` lines of one event are joined with a newline. The event `d` is not finished by a blank line, so it is absent from the result.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does a receiver do when a ping arrives in the middle of a fragmented message?

- A) closes the connection
- B) discards the fragments collected so far
- C) answers with a pong carrying the same data and keeps assembling the message
- D) ignores the ping

<details><summary>Answer</summary>

**C.** Control frames may be interleaved between fragments and do not interrupt the message.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What will the code print?

```python
frame = encode_frame(BINARY, bytes(200), mask_key=b"abcd")
print(len(frame) - 200)
```

<details><summary>Answer</summary>

```text
8
```

200 bytes do not fit into the 7-bit length, so 2 length bytes are added (2 + 2 = 4 header bytes in total), and a masked frame adds 4 more bytes of key.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does RPC need a request identifier?

- A) for encryption
- B) to tie a reply to a request when replies arrive in arbitrary order
- C) so the server knows the client's IP
- D) the identifier is only for debugging

<details><summary>Answer</summary>

**B.** This is how one connection carries many simultaneous calls without fast ones being blocked by slow ones.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What will the code print?

```python
print(varint(127).hex(), varint(128).hex())
```

<details><summary>Answer</summary>

```text
7f 8001
```

127 fits in 7 bits (`7f`), while 128 needs two bytes: the low 7 bits `00` with the continuation flag (`80`) and then `01`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"The call `transfer(100)` ended with a timeout, so the server did not execute it, and it is safe to retry."

<details><summary>Answer</summary>

A timeout only says that the client did not wait for a reply. The server may have executed the operation and the reply got lost. A retry will make the transfer twice. You need idempotency: an idempotency key by which the server recognizes a repeat.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Which statement is wrong?

- [ ] A) only valid UTF-8 is allowed in a WebSocket text frame
- [ ] B) an `int32` with the value `-1` takes 10 bytes in Protocol Buffers
- [ ] C) the WebSocket mask protects data from eavesdropping
- [ ] D) close code `1006` is not transmitted over the network

<details><summary>Answer</summary>

**C.** The mask key is sent in the frame itself, so this is not encryption; the mask protects transparent proxies from "planted" requests. For confidentiality you need `wss://` (TLS). The other statements are true.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

A WebSocket chat runs on three servers behind a load balancer. Users complain that some messages do not reach the room's participants, and after a deploy everyone reconnects at once and the service goes down. What do you suggest?

<details><summary>Key points of the answer</summary>

- A shared bus (Redis pub/sub, a broker): a message that arrives at one server reaches all of them.
- A load balancer that supports long-lived connections and graceful draining of servers (connection draining).
- Client reconnection with growing pauses and random spread, so as not to create an avalanche.
- Message sequence numbers and re-synchronization after reconnecting.
- Heartbeat, limits on message size and on the per-client send queue.

</details>

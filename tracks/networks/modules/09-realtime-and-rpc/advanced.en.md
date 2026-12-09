---
title: "Real-time communication and RPC: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 09-realtime-and-rpc
part: 2
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Real-time communication and RPC: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Preparation

The examples in this file use the frame functions from the [basics](basics.en.md): the handshake and frame encoding and decoding (the same code gathered into one block).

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

## WebSocket fragmentation and control frames

A large message can be split into several frames: the first carries the type (text or binary) and `FIN=0`, the others have opcode `0` (continuation), and the last has `FIN=1`. **Control** frames (ping, pong, close) are allowed between fragments: they are not fragmented and must not wait for the message to end. A receiver must answer a ping with a pong carrying the same data — this is how you check the connection is alive:

```python
# a message split into fragments: first frame has opcode TEXT and FIN=0,
# the rest use opcode 0 (continuation); control frames may be interleaved
stream = (encode_frame(TEXT, b"Hel", fin=False)
          + encode_frame(PING, b"are you there?")
          + encode_frame(0x0, b"lo ", fin=False)
          + encode_frame(0x0, b"world", fin=True))

message, opcode, rest = b"", None, stream
while rest:
    fin, op, payload, rest = decode_frame(rest)
    if op == PING:
        print("ping ->", payload, "-> answer with a pong carrying the same payload")
        continue
    if op != 0x0:
        opcode = op
    message += payload
    if fin:
        print("message:", message, "type:", "text" if opcode == TEXT else "binary")
```

```text
ping -> b'are you there?' -> answer with a pong carrying the same payload
message: b'Hello world' type: text
```

Opcode `0x0` in the stream is a continuation; the message is complete only when a frame with `FIN=1` arrives.

## Closing and codes

Closing is also a frame (opcode `8`): the first two bytes of data are the reason code, followed by optional text. One side sends close, the other answers with the same frame, and only then does the TCP connection close. Common codes: `1000` — normal closure, `1001` — "going away" (page closed, server restarting), `1002` — protocol violation, `1007` — data does not match the type (for example invalid UTF-8 in a text frame), `1008` — policy violated, `1009` — message too big, `1011` — internal server error.

## Liveness and reconnection

[TCP](../03-tcp-and-udp/overview.en.md) does not notice by itself that the peer vanished without closing ([socket programming](../08-sockets/expert.en.md)), and proxies and load balancers close "silent" connections. So:

- an application **heartbeat**: a ping every 20–30 seconds and a timeout waiting for the pong; for SSE, a `: keep-alive` comment;
- **reconnection with growing pauses and random spread** (exponential backoff with jitter), so thousands of clients do not reconnect at the same moment after a failure;
- after reconnecting, **restore state**: SSE has this built in (`Last-Event-ID`, see the [basics](basics.en.md)), WebSocket has no such mechanism, and you must introduce message sequence numbers yourself;
- the server must limit message size and the send queue for a slow client, otherwise one "slow" client eats the memory (backpressure).

## Scaling

A connection lives on a specific server, so "send to everyone" requires a shared bus: Redis pub/sub, a message broker or a dedicated gateway. A load balancer must handle long-lived connections and not cut them on every update. More in the module about load balancing (in the [track](../../overview.en.md) roadmap).

## RPC: the idea and the pitfalls

**RPC** (remote procedure call) makes calling a function on another machine look like a local call. But a network call has what a local one lacks: it may not arrive, may arrive twice, may execute and lose its reply, may take long. So good RPC has: **deadlines** (how long to wait), **error codes**, **idempotency** for safe retries and **matching a reply to a request** by an identifier.

### Protocol Buffers: a compact binary format

In Protocol Buffers a message is a set of "tag — value" pairs. Tag = `(field_number << 3) | wire_type`. Integers are encoded as a **varint**: 7 bits of data per byte, the high bit means "more bytes follow". Strings and nested messages go as "length + bytes". This is how `{id = 150, name = "testing"}` is encoded, and then the message is packed into a gRPC frame: 1 byte "compressed or not" and 4 bytes of length before the data (the same length prefix as in [framing](../08-sockets/advanced.en.md)):

```python
import struct


def varint(n):
    """Protobuf base-128 varint: 7 bits per byte, high bit = more bytes follow."""
    out = bytearray()
    while True:
        byte = n & 0x7F
        n >>= 7
        out.append(byte | (0x80 if n else 0))
        if not n:
            return bytes(out)


def read_varint(data):
    n = shift = 0
    for i, byte in enumerate(data):
        n |= (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return n, data[i + 1:]
    raise ValueError("truncated varint")


# the example from the protobuf documentation: field 1 = 150 is 08 96 01
print(varint(150).hex(), varint(1).hex(), varint(300).hex())
print(read_varint(varint(300)))

# message { int32 id = 1; string name = 2; }: tag = (field_number << 3) | wire_type
msg = bytes([1 << 3 | 0]) + varint(150) + bytes([2 << 3 | 2]) + varint(7) + b"testing"
print(msg.hex())

# gRPC message framing: 1 byte compressed flag + 4 byte big-endian length + payload
frame = struct.pack("!BI", 0, len(msg)) + msg
print(frame[:5].hex(), len(frame))
```

```text
9601 01 ac02
(300, b'')
089601120774657374696e67
000000000c 17
```

`08 96 01` is the classic example from the Protocol Buffers documentation: field 1 with the value 150. The frame has 17 bytes: 5 bytes of header and 12 bytes of data.

### Multiplexing calls

One connection can carry many simultaneous calls if each has an `id`. Replies come in any order, and it is the `id` that ties them to requests; a slow call does not delay a fast one:

```python
import json
import socket
import struct
import threading
import time


def send(sock, obj):
    body = json.dumps(obj).encode()
    sock.sendall(struct.pack("!I", len(body)) + body)


def recv_exact(sock, n):
    data = b""
    while len(data) < n:
        chunk = sock.recv(n - len(data))
        if not chunk:
            raise ConnectionError("closed")
        data += chunk
    return data


def recv(sock):
    (n,) = struct.unpack("!I", recv_exact(sock, 4))
    return json.loads(recv_exact(sock, n))


def serve(conn):
    """Handle every request in its own thread: a slow call must not block the fast one."""
    lock = threading.Lock()

    def handle(req):
        time.sleep(req["params"]["delay"])
        with lock:
            send(conn, {"id": req["id"], "result": req["params"]["delay"] * 10})

    try:
        while True:
            threading.Thread(target=handle, args=(recv(conn),)).start()
    except ConnectionError:
        pass


a, b = socket.socketpair()
threading.Thread(target=serve, args=(b,), daemon=True).start()

send(a, {"id": 1, "method": "slow", "params": {"delay": 0.3}})
send(a, {"id": 2, "method": "fast", "params": {"delay": 0.0}})
print([recv(a)["id"] for _ in range(2)])      # responses come back out of order; "id" matches them
a.close()
```

```text
[2, 1]
```

The fast call (`id` 2) returned before the slow one (`id` 1). In gRPC the role of `id` is played by [HTTP/2](../07-http2-http3/overview.en.md) streams: each call goes in its own stream, and head-of-line blocking at the HTTP level does not occur (at the TCP level it does, see the HTTP/3 module).

### gRPC: what it adds on top

gRPC is RPC over HTTP/2: the contract is described in a `.proto` file, client and server code is generated from it, and messages are encoded with Protocol Buffers. There are four kinds of calls: unary (one request — one reply), server streaming, client streaming and bidirectional. Each call has a **deadline** (passed to the server and respected in nested calls), metadata (headers) and a **status code** (`OK`, `DEADLINE_EXCEEDED`, `UNAVAILABLE`, `NOT_FOUND` and others).

## Best practices

- For "the server tells the client" without messages back, take SSE: simpler than WebSocket and it reconnects by itself.
- For WebSocket build in a heartbeat, size limits, reconnection and a version of the message protocol.
- Give every RPC call a deadline; only idempotent calls may be retried automatically.
- Do not change the numbers of existing Protocol Buffers fields: old clients will break; add new fields with new numbers.
- Do not keep state only in the connection: it disappears on reconnect.

## Common mistakes

- ❌ No timeout on a call → ✅ a deadline on every call, otherwise a hung server hangs the client.
- ❌ Automatic retries for non-idempotent operations → ✅ an idempotency key, or retry only reads.
- ❌ Reading WebSocket data as "one message — one read" → ✅ assemble fragments by `FIN`.
- ❌ Broadcasting to all clients from one process with several server instances → ✅ a shared message bus.

## Comparison with other technologies

- In [Python](../../../python/overview.en.md) ready-made WebSocket and gRPC servers are built on `asyncio`; frames and sockets are hidden in libraries.
- REST over HTTP is simpler, caches better and is understood by any client; gRPC is more compact, faster and stricter about the contract, but fits a public browser API less well.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md), [socket programming](../08-sockets/overview.en.md)

## Sources

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)

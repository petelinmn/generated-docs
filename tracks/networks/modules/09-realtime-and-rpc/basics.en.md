---
title: "Real-time communication and RPC: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 09-realtime-and-rpc
part: 1
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Real-time communication and RPC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../05-http/overview.en.md), [socket programming](../08-sockets/overview.en.md) · **Time:** ~1.5 h

## Why it matters

In the "request — response" model ([HTTP](../05-http/basics.en.md)) the client asks the server itself. If you need to show a new message or a price instantly, you have to choose a way to deliver data "from server to client".

## Ways for the server to write first

| Way | How it works | Direction | Notes |
|---|---|---|---|
| Polling | the client asks every N seconds | client → server | simple, but up to N seconds of delay and many empty requests |
| Long polling | the server holds the request open until data appears | client → server | fewer empty replies, but a new request for every event |
| SSE | one HTTP response stream `text/event-stream` | server → client | text, auto-reconnect, works over plain HTTP |
| WebSocket | the connection is "upgraded" from HTTP to a two-way channel | both ways | text and binary data, its own frame protocol |

## WebSocket: the handshake

A connection starts as an ordinary HTTP/1.1 `GET` with the headers `Upgrade: websocket` and `Sec-WebSocket-Key` (a random value). The server replies `101 Switching Protocols` with a `Sec-WebSocket-Accept` header: the SHA-1 of the client's key concatenated with a constant string from the standard, in base64. This lets the client make sure a WebSocket server answered, not a random HTTP cache:

```python
import base64
import hashlib

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


# the example key from RFC 6455, section 1.3
key = "dGhlIHNhbXBsZSBub25jZQ=="
print(accept_key(key))
print(accept_key(key) == "s3pPLMBiTxaQ9kYGzzhZRbK+xOo=")
```

```text
s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
True
```

The value matches the example in [RFC 6455](https://www.rfc-editor.org/rfc/rfc6455). After the 101 reply the same [TCP](../03-tcp-and-udp/overview.en.md) connection carries no more HTTP messages, only WebSocket frames.

## WebSocket: frames

Every frame starts with a header: the FIN bit (whether this is the last frame of the message), an opcode (`1` — text, `2` — binary data, `8` — close, `9` — ping, `10` — pong), the mask bit and the length. The length is encoded in a variable way: up to 125 bytes in one byte, up to 65,535 in 2 more bytes, above that in 8 bytes. The client **must** mask its frames with a 4-byte key (XOR); the server does not mask its frames:

```python
import struct

TEXT, BINARY, CLOSE, PING, PONG = 0x1, 0x2, 0x8, 0x9, 0xA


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


# RFC 6455, section 5.7: a masked "Hello" and an unmasked one
masked = encode_frame(TEXT, b"Hello", mask_key=bytes([0x37, 0xFA, 0x21, 0x3D]))
print(masked.hex())
print(encode_frame(TEXT, b"Hello").hex())
print(decode_frame(masked))

# header size grows with the payload length: 2, 4 and 10 bytes
for size in (125, 126, 65535, 65536):
    print(size, len(encode_frame(BINARY, bytes(size))) - size)
```

```text
818537fa213d7f9f4d5158
810548656c6c6f
(True, 1, b'Hello', b'')
125 2
126 4
65535 4
65536 10
```

The first two lines are examples from the standard: a masked `Hello` takes 11 bytes, an unmasked one 7. The header takes 2, 4 or 10 bytes depending on the data length.

## WebSocket in practice

A minimal server: accept a connection, read the HTTP request, reply `101`, then read frames. Below everything is done by hand on sockets (real projects use ready-made libraries; here the point is to see what happens "inside"):

```python
import socket
import threading


def read_headers(conn):
    data = b""
    while b"\r\n\r\n" not in data:
        data += conn.recv(1024)
    return data.decode("ascii")


def recv_exact(conn, n):
    data = b""
    while len(data) < n:
        chunk = conn.recv(n - len(data))
        if not chunk:
            raise ConnectionError("closed")
        data += chunk
    return data


def read_frame(conn):
    head = recv_exact(conn, 2)
    n = head[1] & 0x7F
    ext = recv_exact(conn, {126: 2, 127: 8}.get(n, 0))   # extended length, if any
    if n == 126:
        (n,) = struct.unpack("!H", ext)
    elif n == 127:
        (n,) = struct.unpack("!Q", ext)
    mask = recv_exact(conn, 4 if head[1] & 0x80 else 0)
    return decode_frame(head + ext + mask + recv_exact(conn, n))


def serve(listener):
    conn, _ = listener.accept()
    with conn:
        request = read_headers(conn)
        key = [l.split(": ")[1] for l in request.split("\r\n")
               if l.lower().startswith("sec-websocket-key")][0]
        conn.sendall(("HTTP/1.1 101 Switching Protocols\r\n"
                      "Upgrade: websocket\r\nConnection: Upgrade\r\n"
                      f"Sec-WebSocket-Accept: {accept_key(key)}\r\n\r\n").encode())
        while True:
            fin, opcode, payload, _ = read_frame(conn)
            if opcode == CLOSE:
                conn.sendall(encode_frame(CLOSE, payload))   # echo the close code
                return
            conn.sendall(encode_frame(TEXT, payload.upper()))  # server frames are not masked


listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
threading.Thread(target=serve, args=(listener,), daemon=True).start()

client = socket.create_connection(listener.getsockname())
client.sendall(b"GET /chat HTTP/1.1\r\nHost: localhost\r\nUpgrade: websocket\r\n"
               b"Connection: Upgrade\r\nSec-WebSocket-Key: dGhlIHNhbXBsZSBub25jZQ==\r\n"
               b"Sec-WebSocket-Version: 13\r\n\r\n")
reply = client.recv(4096).decode()
print(reply.splitlines()[0])
print([l for l in reply.splitlines() if l.startswith("Sec-WebSocket-Accept")][0])

key = b"\x01\x02\x03\x04"                               # clients must mask every frame
client.sendall(encode_frame(TEXT, b"hello", mask_key=key))
print(decode_frame(client.recv(1024))[:3])
client.sendall(encode_frame(CLOSE, struct.pack("!H", 1000), mask_key=key))   # 1000 = normal closure
fin, opcode, payload, _ = decode_frame(client.recv(1024))
print(opcode == CLOSE, struct.unpack("!H", payload)[0])
client.close()
```

```text
HTTP/1.1 101 Switching Protocols
Sec-WebSocket-Accept: s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
(True, 1, b'HELLO')
True 1000
```

The client sent the text `hello`, the server replied with a `HELLO` frame, and answered the close frame with code `1000` (normal closure) with the same frame.

## SSE: an event stream

The server replies `Content-Type: text/event-stream` and does not close the response but keeps appending events. An event is lines of `field: value` finished by a **blank line**. Fields: `data` (several lines are joined with a newline), `event` (type name), `id` (the last identifier), `retry` (the pause before reconnecting); a line starting with `:` is a comment (often used as a keep-alive). Parsing a stream:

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


body = (": keep-alive\n"
        "id: 1\ndata: first\n\n"
        "event: price\ndata: {\"btc\":\n"
        "data: 100}\n\n"
        "retry: 3000\n"
        "data: unfinished")
for ev in parse_sse(body):
    print(ev)
```

```text
{'event': 'message', 'data': 'first', 'id': '1'}
{'event': 'price', 'data': '{"btc":\n100}', 'id': '1'}
```

Now a real server on `http.server` and a client: after a drop the browser reconnects itself and sends the `Last-Event-ID` header so the server resumes from the right place:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        last = self.headers.get("Last-Event-ID", "0")      # sent by the browser on reconnect
        self.send_response(200)
        self.send_header("Content-Type", "text/event-stream")
        self.send_header("Cache-Control", "no-cache")
        self.end_headers()
        for i in range(int(last) + 1, int(last) + 4):
            self.wfile.write(f"id: {i}\ndata: tick {i}\n\n".encode())
            self.wfile.flush()                             # push each event immediately

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
port = server.server_address[1]


def fetch(headers=None):
    conn = http.client.HTTPConnection("127.0.0.1", port)
    conn.request("GET", "/events", headers=headers or {})
    resp = conn.getresponse()
    body = resp.read().decode()           # the handler closes the stream after 3 events
    conn.close()
    return resp.getheader("Content-Type"), list(parse_sse(body))


ctype, events = fetch()
print(ctype, [e["data"] for e in events])
ctype, events = fetch({"Last-Event-ID": "3"})     # resume after the last seen event
print([e["data"] for e in events])
server.shutdown()
```

```text
text/event-stream ['tick 1', 'tick 2', 'tick 3']
['tick 4', 'tick 5', 'tick 6']
```

## Beginner mistakes

- ❌ Treating WebSocket as a replacement for HTTP for everything → ✅ for ordinary requests HTTP is simpler, cacheable and easier to scale.
- ❌ Forgetting the blank line after an SSE event → ✅ without it the event is not delivered (the last event in the example above was left unfinished).
- ❌ Sending unmasked frames from the client → ✅ the server must close such a connection.
- ❌ Not answering ping → ✅ the connection will be considered dead.
- ❌ Relying on the connection living forever → ✅ you need reconnection and re-synchronization of state.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md), [socket programming](../08-sockets/overview.en.md)

## Sources

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [WHATWG HTML: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [MDN: WebSocket API](https://developer.mozilla.org/en-US/docs/Web/API/WebSockets_API)

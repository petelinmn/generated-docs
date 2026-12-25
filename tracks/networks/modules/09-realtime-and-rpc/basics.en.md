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
updated: 2026-12-24
---

# Real-time communication and RPC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../05-http/overview.en.md), [socket programming](../08-sockets/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 05](../05-http/basics.en.md) described the “request — response” model where the initiator is always the client, and [module 08](../08-sockets/basics.en.md) the sockets that allow writing in both directions. Here the ways are studied in which a server tells a client news on its own, and function calls over the network. By the end of the module the reader can:

- compare polling, long polling, SSE and WebSocket by latency and load;
- describe the WebSocket handshake and frames and the SSE event stream format;
- call a remote function (RPC) and handle errors, notifications and batches;
- choose a way for a task.

## The model: a call “ring me when there is news”

HTTP by default works like this: the client asks, the server answers. If the client waits for an event, it has to call again and again — **polling**: the more often, the smaller the delay and the more requests wasted. **Long polling** keeps a request open until news appears. **SSE** (server-sent events) is an open HTTP response to which the server appends events, in one direction. **WebSocket** is a connection upgraded from HTTP, through which both sides send messages as frames at any moment. **RPC** (remote procedure call) is a call of a remote function like a local one: a method name, parameters, a result or an error; the format may be text (JSON-RPC) or binary (gRPC on HTTP/2).

```mermaid
flowchart LR
  P["Polling<br/>request - response - pause - request"] --> S["Server"]
  L["Long polling<br/>a request waits for news"] --> S
  E["SSE<br/>one connection, events to the client"] --> S
  W["WebSocket<br/>two-way channel"] --> S
  R["RPC<br/>method call: name, parameters, result"] --> S
```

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

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`http.server`, `http.client`, `json`). Run: `python app.py`. The timing part of the scenario is an arithmetic model without a network.

## A scenario: how a client learns about events and calls server functions

Two tasks in one example. The first: the server gets news at 3.2, 7.9, 8.1, 14.6 and 21.0 seconds, and the client must learn about it; polling (every 10, 2 and 1 seconds) and a permanent connection with server-initiated sending (SSE or WebSocket) are compared. The second: a small warehouse service with function calls over the JSON-RPC 2.0 protocol over HTTP, including errors, notifications and a batch call.

`app.py`:

```python
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, HTTPServer

# --- 1. How fast does a client learn about events? A timeline model ---------
EVENTS = [3.2, 7.9, 8.1, 14.6, 21.0]       # seconds when the server has news
HORIZON = 30                                # observation window, seconds

def polling(interval):
    """Client asks every `interval` s; each answer carries what appeared since."""
    asks = [t for t in range(interval, HORIZON + 1, interval)]
    delays = []
    for e in EVENTS:
        next_ask = min(a for a in asks if a >= e)
        delays.append(next_ask - e)
    return len(asks), sum(delays) / len(delays)

def push(latency=0.05):
    """WebSocket or SSE: one open connection, the server writes when it has news."""
    return 1, latency

for name, (requests, delay) in (("polling every 10 s", polling(10)),
                                ("polling every 2 s", polling(2)),
                                ("polling every 1 s", polling(1)),
                                ("push (SSE / WebSocket)", push())):
    print(f"{name:24} requests: {requests:2}, average delay: {delay:5.2f} s")

# --- 2. A minimal RPC: JSON-RPC 2.0 over HTTP --------------------------------
STOCK = {"book": 5, "pen": 0}

def get_stock(item):
    if item not in STOCK:
        raise KeyError(item)
    return STOCK[item]

def reserve(item, qty):
    if STOCK.get(item, 0) < qty:
        raise ValueError("not enough stock")
    STOCK[item] -= qty
    return STOCK[item]

METHODS = {"get_stock": get_stock, "reserve": reserve}

def dispatch(req):
    rid = req.get("id")
    method = METHODS.get(req.get("method"))
    if method is None:
        resp = {"error": {"code": -32601, "message": "Method not found"}}
    else:
        try:
            params = req.get("params", [])
            result = method(**params) if isinstance(params, dict) else method(*params)
            resp = {"result": result}
        except TypeError:
            resp = {"error": {"code": -32602, "message": "Invalid params"}}
        except (KeyError, ValueError) as e:
            resp = {"error": {"code": -1, "message": str(e)}}
    return None if rid is None else {"jsonrpc": "2.0", "id": rid, **resp}   # no id: notification

class Rpc(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_POST(self):
        req = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        out = [r for r in map(dispatch, req) if r] if isinstance(req, list) else dispatch(req)
        body = json.dumps(out).encode() if out else b""
        self.send_response(200 if out else 204)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass

server = HTTPServer(("127.0.0.1", 0), Rpc)
threading.Thread(target=server.serve_forever, daemon=True).start()
conn = http.client.HTTPConnection("127.0.0.1", server.server_port)

def rpc(payload):
    conn.request("POST", "/", json.dumps(payload))
    r = conn.getresponse()
    body = r.read()
    return r.status, json.loads(body) if body else None

print(rpc({"jsonrpc": "2.0", "id": 1, "method": "get_stock", "params": ["book"]}))
print(rpc({"jsonrpc": "2.0", "id": 2, "method": "reserve", "params": {"item": "book", "qty": 2}}))
print(rpc({"jsonrpc": "2.0", "id": 3, "method": "reserve", "params": {"item": "pen", "qty": 1}}))
print(rpc({"jsonrpc": "2.0", "id": 4, "method": "refund", "params": []}))
print(rpc({"jsonrpc": "2.0", "id": 5, "method": "get_stock", "params": []}))
print(rpc({"jsonrpc": "2.0", "method": "reserve", "params": ["book", 1]}))        # notification
print(rpc([{"jsonrpc": "2.0", "id": 6, "method": "get_stock", "params": ["book"]},
           {"jsonrpc": "2.0", "id": 7, "method": "get_stock", "params": ["pen"]}]))
conn.close()
server.shutdown()
```

```text
polling every 10 s       requests:  3, average delay:  5.04 s
polling every 2 s        requests: 15, average delay:  1.04 s
polling every 1 s        requests: 30, average delay:  0.44 s
push (SSE / WebSocket)   requests:  1, average delay:  0.05 s
(200, {'jsonrpc': '2.0', 'id': 1, 'result': 5})
(200, {'jsonrpc': '2.0', 'id': 2, 'result': 3})
(200, {'jsonrpc': '2.0', 'id': 3, 'error': {'code': -1, 'message': 'not enough stock'}})
(200, {'jsonrpc': '2.0', 'id': 4, 'error': {'code': -32601, 'message': 'Method not found'}})
(200, {'jsonrpc': '2.0', 'id': 5, 'error': {'code': -32602, 'message': 'Invalid params'}})
(204, None)
(200, [{'jsonrpc': '2.0', 'id': 6, 'result': 2}, {'jsonrpc': '2.0', 'id': 7, 'result': 0}])
```

### Walkthrough

- Polling every 10 seconds makes just 3 requests, but news waits 5.04 s on average. Polling every 1 second reduces the wait to 0.44 s at the price of 30 requests in 30 seconds, most of which return “nothing new”. Lowering the delay, polling raises the load: the two quantities are tied through the interval.
- A permanent connection: one “request” for the whole window, the delay is only the delivery time (about 0.05 s in the model). The server writes to the client when it has something to report (SSE is a one-way stream over HTTP, WebSocket is a two-way channel). The price is holding a connection on the server for each client.
- In RPC the client calls a method like a function: `get_stock("book")` returned `5`, `reserve` reduced the stock to 3. An application error (`not enough stock`), an unknown method (`-32601`) and invalid parameters (`-32602`) are returned in the `error` field with a code, and the HTTP status stays `200`: the transport worked, the error belongs to the call.
- A call without an `id` is a notification: there is no response (`204`) but the action was done (the stock became 2). A batch call combines several requests into one exchange and returns the answers by `id`. A retry of `reserve` after a timeout would deduct the goods a second time: RPC does not make a call idempotent by itself, that is the responsibility of the API designer.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| status of a long operation, rare updates | polling every few seconds | WebSocket: excessive |
| an event feed, notifications, progress server → client | SSE | polling once a second |
| chat, collaborative editing, games | WebSocket | polling: large delay |
| calling functions between own services | RPC (gRPC, JSON-RPC) | building URLs by hand |
| a public API, caching, simplicity | REST over HTTP ([module 05](../05-http/overview.en.md)) | RPC: harder to cache |
| balancing long connections | accounting of connections ([module 11](../11-load-balancing-and-cdn/overview.en.md)) | round robin without accounting |

Comparison with analogues: SSE is simpler than WebSocket: it is ordinary HTTP, reconnects by itself and passes proxies, but works only from server to client and in text. WebSocket is two-way and suits interactivity, but needs its own message protocol and care with reconnecting. Polling is simple and compatible with everything but wastes requests. gRPC uses HTTP/2 ([module 07](../07-http2-http3/overview.en.md)) and a binary format, which is beneficial inside a system but inconvenient directly from a browser. How RPC differs from REST and how to build APIs, see [Microservices](../../../microservices/overview.en.md).

## Try it yourself

1. Set polling every 5 seconds. How many requests and what average delay?
2. Repeat `reserve` because of a timeout. What happens to the stock and how to avoid it?
3. Add a call `get_stock("ghost")` to the batch. What do the other calls of the batch return?

<details>
<summary>Answers</summary>

1. 6 requests and an average delay of 2.04 s: between 10 s (3 requests, 5.04 s) and 2 s (15 requests, 1.04 s). The choice of the interval is a compromise between load and freshness.
2. The goods are deducted once more: `reserve` is not idempotent. The way is to pass a unique operation identifier and store the result of the executed ones (an idempotency key) or to design the call as “set the value”.
3. The other calls return as usual; for `ghost` there is an `error` object with the code `-1` and the message `'ghost'`. An error of one batch element does not cancel the rest.

</details>

## Summary

- Polling is simple but delay and load are inversely tied through the interval.
- SSE is a one-way event stream over HTTP, WebSocket is a two-way channel; both hold a connection on the server.
- RPC makes a network call look like a function call; an error of a call is not an error of the transport.
- A notification is a call without a response; a batch combines calls into one exchange.
- Idempotence of a call must be designed: the network may lose a response and the client will repeat the request.

**Next:** how the network copes with losses and congestion is in [module 10](../10-congestion-control/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md), [socket programming](../08-sockets/overview.en.md)

## Sources

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [WHATWG HTML: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [MDN: WebSocket API](https://developer.mozilla.org/en-US/docs/Web/API/WebSockets_API)

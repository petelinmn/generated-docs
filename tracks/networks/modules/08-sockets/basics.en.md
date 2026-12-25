---
title: "Socket programming: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 08-sockets
part: 1
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# Socket programming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 03](../03-tcp-and-udp/basics.en.md) explained TCP and UDP, and a socket is the programming interface to them. Here it is studied how work with sockets is arranged in a program and how a server serves many clients. By the end of the module the reader can:

- describe the lifecycle of a socket: creation, binding, listening, accepting, exchange, closing;
- write an echo server and handle the end of a stream;
- choose a concurrency model: one at a time, threads, a selector;
- read socket errors.

## The model: a telephone exchange

A **socket** is a “socket outlet” for communication: an object through which a program reads and writes. A server socket goes through the steps `bind` (attach to an address and port), `listen` (start accepting), `accept` (take the next connection — get a new socket for a specific client). A client socket — `connect`. Then `send` and `recv`, at the end `close`. Operations are **blocking** by default: `recv` waits for data, and while it waits the thread does nothing else. There are three approaches to serving many clients: **one at a time** (simple, but one silent client blocks everyone), **a thread per connection** (clear, but expensive with thousands of clients), **multiplexing** (`select`/`epoll`): one thread asks the kernel which sockets are ready and works only with them. The analogy is an exchange operator: either each subscriber has an operator of their own, or one operator watches all the lamps at once.

```mermaid
flowchart TB
  S["server socket: bind, listen"] --> A["accept"]
  A --> C1["client 1 socket"]
  A --> C2["client 2 socket"]
  C1 --> R["recv / sendall"]
  C2 --> R
  R --> X["close"]
```

## Why it matters

Every library for HTTP or a database ends up calling the same system functions. If you understand sockets, it is easier to analyze hangs, drops and "strange" connection errors, and your own protocols are written without guesswork.

## The lifecycle

A **server** has four steps: `socket` creates a socket, `bind` fixes an address and port to it, `listen` switches it to listening mode (the kernel accepts [TCP](../03-tcp-and-udp/overview.en.md) handshakes into a queue), `accept` takes the next established connection and returns a new socket for talking to that client. A **client**: `socket`, `connect`, then data exchange. The listening socket and the connection socket are different objects.

## An echo server

The server accepts one client and replies with its own data in upper case. Port `0` means "any free one", and you find it out through `getsockname`:

```python
import socket
import threading

server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(("127.0.0.1", 0))                 # port 0: the OS picks a free port
server.listen()
port = server.getsockname()[1]

def serve_one():
    conn, addr = server.accept()              # blocks until a client connects
    with conn:
        while data := conn.recv(1024):        # b"" means the peer closed its side
            conn.sendall(data.upper())

t = threading.Thread(target=serve_one)
t.start()

with socket.create_connection(("127.0.0.1", port)) as client:
    client.sendall(b"hello")
    print(client.recv(1024))
    client.sendall(b"sockets")
    print(client.recv(1024))
t.join()
server.close()
```

```text
b'HELLO'
b'SOCKETS'
```

The client function `socket.create_connection` resolves the name itself ([DNS](../04-dns/overview.en.md)) and connects. The loop `while data := conn.recv(1024)` runs until the client closes the connection.

## End of stream

When the peer has closed its side, `recv` returns empty `bytes` (`b""`). This is normal completion, not an exception. Closing can be **half-way**: `shutdown(SHUT_WR)` says "I will not write any more", but reading stays open. This is how a client tells the server the request is finished and still receives the reply:

```python
import socket
import threading

server = socket.socket()
server.bind(("127.0.0.1", 0))
server.listen()
received = []

def serve_one():
    conn, _ = server.accept()
    with conn:
        while chunk := conn.recv(1024):       # reads until the client signals "no more data"
            received.append(chunk)
        conn.sendall(b"got %d bytes" % sum(map(len, received)))   # the reply still goes through

t = threading.Thread(target=serve_one)
t.start()
with socket.create_connection(server.getsockname()) as client:
    client.sendall(b"abc")
    client.sendall(b"defg")
    client.shutdown(socket.SHUT_WR)           # half-close: I will not send more, but I can still read
    print(client.recv(1024))
    print(client.recv(1024))                  # the server closed too: end of stream
t.join()
server.close()
```

```text
b'got 7 bytes'
b''
```

The server read until the client declared the end of data, and only then answered `got 7 bytes` (3 + 4 bytes). The client's second `recv` returned `b""`: the server closed the connection.

## TCP and UDP in the API

`SOCK_STREAM` is TCP (a stream, reliable, connection-oriented), `SOCK_DGRAM` is UDP (datagrams with no guarantees; `sendto` and `recvfrom` without `connect` and `accept`). UDP examples are in the [module on TCP and UDP](../03-tcp-and-udp/basics.en.md).

## Beginner mistakes

- ❌ Assuming one `send` corresponds to one `recv` → ✅ TCP does not preserve message boundaries ([advanced theory](advanced.en.md)).
- ❌ Not checking for an empty `recv` result → ✅ `b""` is the end of the stream; otherwise the loop spins forever.
- ❌ Using `send` without checking the number of bytes sent → ✅ `sendall` sends everything or raises an exception.
- ❌ Hard-coding the server port in tests → ✅ port `0` and `getsockname`.
- ❌ Forgetting to close sockets → ✅ the `with` context manager.

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`socket`, `selectors`, `threading`). Run: `python app.py`. The servers listen on `127.0.0.1` on a free port; timeouts of 0.1 s allow stopping the servers by a flag.

## A scenario: a server hampered by a silent client

A client connects to an echo server and sends nothing, then a second client with the request `ping`. Three servers organise work with connections in different ways: one client at a time, a thread per connection, and one thread with a selector (`selectors`) that asks the kernel which sockets are ready. It is checked whether the second client gets an answer within 0.6 s. At the end — the behaviour of a socket whose other side is closed.

`app.py`:

```python
import selectors
import socket
import threading

def listener():
    s = socket.socket()
    s.bind(("127.0.0.1", 0))
    s.listen()
    return s

def serial_server(srv, stop):
    """One client at a time: recv blocks while the first client is silent."""
    srv.settimeout(0.1)
    while not stop.is_set():
        try:
            conn, _ = srv.accept()
        except socket.timeout:
            continue
        with conn:
            while not stop.is_set():
                try:
                    conn.settimeout(0.1)
                    data = conn.recv(1024)
                except socket.timeout:
                    continue
                if not data:
                    break
                conn.sendall(data.upper())

def threaded_server(srv, stop):
    srv.settimeout(0.1)

    def handle(conn):
        with conn:
            conn.settimeout(0.1)
            while not stop.is_set():
                try:
                    data = conn.recv(1024)
                except socket.timeout:
                    continue
                if not data:
                    return
                conn.sendall(data.upper())

    while not stop.is_set():
        try:
            conn, _ = srv.accept()
        except socket.timeout:
            continue
        threading.Thread(target=handle, args=(conn,), daemon=True).start()

def selector_server(srv, stop):
    """One thread, many sockets: ask the OS which ones are ready."""
    sel = selectors.DefaultSelector()
    srv.setblocking(False)
    sel.register(srv, selectors.EVENT_READ)
    while not stop.is_set():
        for key, _ in sel.select(timeout=0.1):
            if key.fileobj is srv:
                conn, _ = srv.accept()
                conn.setblocking(False)
                sel.register(conn, selectors.EVENT_READ)
            else:
                conn = key.fileobj
                data = conn.recv(1024)
                if data:
                    conn.sendall(data.upper())
                else:
                    sel.unregister(conn)
                    conn.close()
    sel.close()

def second_client_served(server):
    srv = listener()
    stop = threading.Event()
    t = threading.Thread(target=server, args=(srv, stop))
    t.start()
    port = srv.getsockname()[1]
    silent = socket.create_connection(("127.0.0.1", port))   # connects, says nothing
    second = socket.create_connection(("127.0.0.1", port), timeout=0.6)
    second.sendall(b"ping")
    try:
        answer = second.recv(1024)
    except socket.timeout:
        answer = None
    for s in (silent, second):
        s.close()
    stop.set()
    t.join()
    srv.close()
    return answer

for name, server in (("one client at a time", serial_server),
                     ("thread per connection", threaded_server),
                     ("selector, one thread", selector_server)):
    print(f"{name:22} second client gets:", second_client_served(server))

# a socket that nobody reads from: the sender notices only through errors
a, b = socket.socketpair()
b.close()
try:
    a.sendall(b"data")
    a.sendall(b"more")
except OSError as e:
    print("write to a closed peer:", type(e).__name__)
print("read from a closed peer:", a.recv(10))
a.close()
```

```text
one client at a time   second client gets: None
thread per connection  second client gets: b'PING'
selector, one thread   second client gets: b'PING'
write to a closed peer: BrokenPipeError
read from a closed peer: b''
```

### Walkthrough

- The “one at a time” server did not answer the second client (`None`): it is busy with the first connection and waits for its data, and does not call `accept` for the next one. The second client connected (the kernel put the connection into the queue) but will not be served until the first closes or sends data.
- A thread per connection (`b'PING'`) solves the problem: each client is handled by its own thread, blocking of one does not hinder another. The price is memory and switching: thousands of threads are heavy.
- The selector (`b'PING'`) does the same with one thread: `select` waits for many sockets at once and returns only the ready ones, so none blocks the rest. This is how `asyncio` and most high-load servers work.
- A closed socket of the peer is seen in two ways: a write raises `BrokenPipeError`, and a read returns an empty string (`b''`). Both reactions must be handled: an empty read is a normal end of the stream.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a learning example, a simple utility | blocking sockets, one client | a complex framework |
| dozens of clients with long calls | a thread per connection | a selector: complicates code |
| thousands of connections, much waiting | a selector or `asyncio` | a thread per connection |
| processor load in a handler | a pool of processes or threads together with a selector | computing in the selector thread |
| a ready protocol | an HTTP/gRPC/WebSocket library | an own protocol on sockets |
| reliability without own retransmissions | TCP ([module 03](../03-tcp-and-udp/basics.en.md)) | UDP without need |

Comparison with analogues: The blocking model is simple but scales by the number of threads. The event model (a selector, `asyncio`, Node.js, Go goroutines with a scheduler on top) withstands tens of thousands of connections on one thread but needs non-blocking code: one long call delays everyone. Real servers ([HTTP](../05-http/overview.en.md), [WebSocket and RPC](../09-realtime-and-rpc/overview.en.md)) build a protocol over these sockets; managing buffers and sending is linked to [congestion control](../10-congestion-control/overview.en.md). Asynchronous code in Python is covered by [asyncio](../../../python/overview.en.md).

## Try it yourself

1. Close the silent client after the second one connects. Does the second client get an answer from the “one at a time” server?
2. What happens on the selector server if `recv` in the handler is replaced with a blocking call that waits long?
3. What does `recv` return after the peer closes and how does it differ from an error?

<details>
<summary>Answers</summary>

1. Yes: the server detects the closing (an empty `recv`), leaves the loop and accepts the next connection; the second client gets `b'PING'`. The order of service is determined by who occupied the server.
2. All clients stop: in one thread a long blocking call delays handling of the rest. So in event servers long operations are moved to threads or made non-blocking.
3. An empty string `b''`: this is a normal end of the stream (the peer closed its sending side), not an error. Errors are `ConnectionResetError`, `BrokenPipeError` and timeouts.

</details>

## Summary

- A socket is the interface of a program to TCP or UDP: `bind`, `listen`, `accept`, `connect`, `send`, `recv`, `close`.
- Operations are blocking: a silent client can stop a simple server.
- For many clients threads or a selector (multiplexing) are used.
- An empty `recv` is the end of the stream; a write to a closed connection raises an error.
- For real protocols ready libraries over sockets are taken.

**Next:** how two-way and remote calls are built — WebSocket, SSE and RPC — is in [module 09](../09-realtime-and-rpc/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)

## Sources

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: Socket Programming HOWTO](https://docs.python.org/3/howto/sockets.html)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)

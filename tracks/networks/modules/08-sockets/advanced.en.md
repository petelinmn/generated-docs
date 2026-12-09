---
title: "Socket programming: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 08-sockets
part: 2
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Socket programming: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Message boundaries

TCP is a stream of bytes: it does not remember how the data was split into `send` calls. Two messages sent in a row may merge into one read, and one large message may arrive in several. So a protocol needs a way to separate messages: a **length prefix** (first the number of bytes, then the data), a **delimiter** (for example the line break in HTTP/1.1 and in text protocols) or a fixed size. Below are a length prefix and a function that reads exactly N bytes in a loop (`recv` may return less). For the demonstration `socketpair` is used — two connected sockets in one process:

```python
import socket
import struct


def send_msg(sock, payload):
    sock.sendall(struct.pack("!I", len(payload)) + payload)     # 4-byte length prefix


def recv_exact(sock, n):
    chunks = []
    while n:
        chunk = sock.recv(n)                  # may return fewer bytes than asked
        if not chunk:
            raise ConnectionError("peer closed in the middle of a message")
        chunks.append(chunk)
        n -= len(chunk)
    return b"".join(chunks)


def recv_msg(sock):
    (length,) = struct.unpack("!I", recv_exact(sock, 4))
    return recv_exact(sock, length)


a, b = socket.socketpair()
send_msg(a, b"first")
send_msg(a, b"second message")
print(recv_msg(b), recv_msg(b))

a.sendall(b"one")
a.sendall(b"two")
print(b.recv(100))                            # without framing the boundary is lost
```

```text
b'first' b'second message'
b'onetwo'
```

Without framing `recv` returned `b'onetwo'`: the boundary between the two `sendall` calls was lost. The same technique is used in [HTTP/2](../07-http2-http3/basics.en.md) (frames with a length in the header) and in most binary protocols.

## Timeouts and errors

By default a socket is blocking: `recv`, `accept` and `connect` wait as long as it takes. Real programs need limits:

- `settimeout(seconds)` — after this a blocking call raises `socket.timeout` (in modern Python this is `TimeoutError`);
- `create_connection(address, timeout=…)` — limits connection setup;
- `setblocking(False)` — a call does not wait and raises `BlockingIOError` if there is no data yet.

```python
import errno
import socket

a, b = socket.socketpair()
b.settimeout(0.2)
try:
    b.recv(10)                                # nothing was sent: waits 0.2 s
except socket.timeout:
    print("recv timed out")

listener = socket.socket()
listener.bind(("127.0.0.1", 0))
port = listener.getsockname()[1]
listener.close()                              # now nothing listens on this port
try:
    socket.create_connection(("127.0.0.1", port), timeout=1)
except ConnectionRefusedError as e:
    print("refused:", errno.errorcode[e.errno])

a.setblocking(False)
try:
    a.recv(10)
except BlockingIOError:
    print("non-blocking socket: would block")
```

```text
recv timed out
refused: ECONNREFUSED
non-blocking socket: would block
```

A refused connection (`ConnectionRefusedError`, ECONNREFUSED) means nobody listens at that address — it is a quick answer, not a timeout. If packets vanish silently (a firewall, an unreachable route), `connect` waits until the timeout. Remember: the `settimeout` timeout applies to a single call, not to the whole operation (see the gotcha in the [expert theory](expert.en.md) and the [exercises](exercises.en.md)).

## Many clients: three approaches

1. **A thread per client.** Simple, but there are many threads and they cost memory; shared data must be protected with locks.
2. **Multiplexing** (`select`, `poll`, `epoll`, the `selectors` module): one thread asks the kernel which sockets are ready and handles only those.
3. **Asynchronous I/O** (`asyncio`): the same principle, but the code is written as sequential with `await`.

Three clients, one thread, `selectors`:

```python
import selectors
import socket

sel = selectors.DefaultSelector()
listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
listener.setblocking(False)
sel.register(listener, selectors.EVENT_READ, "accept")
clients = [socket.create_connection(listener.getsockname()) for _ in range(3)]   # three clients, one thread


def handle_events(replies):
    for key, _ in sel.select(timeout=0.5):
        if key.data == "accept":
            conn, _ = listener.accept()
            conn.setblocking(False)
            sel.register(conn, selectors.EVENT_READ, "client")
        else:
            data = key.fileobj.recv(100)
            if data:
                key.fileobj.sendall(data.upper())
                replies.append(data)
            else:
                sel.unregister(key.fileobj)
                key.fileobj.close()


replies = []
while len(sel.get_map()) < 4:                 # the listener plus three accepted connections
    handle_events(replies)
for i, c in enumerate(clients):
    c.sendall(f"client {i}".encode())
while len(replies) < 3:
    handle_events(replies)
print(sorted(replies))
print([c.recv(100) for c in clients])
for c in clients:
    c.close()
```

```text
[b'client 0', b'client 1', b'client 2']
[b'CLIENT 0', b'CLIENT 1', b'CLIENT 2']
```

The sockets are non-blocking, and the loop reacts to events: "there is a new connection on the listening socket", "data arrived on a client socket".

The same server on `asyncio`:

```python
import asyncio


async def handle(reader, writer):
    while data := await reader.read(100):
        writer.write(data.upper())
        await writer.drain()
    writer.close()


async def main():
    server = await asyncio.start_server(handle, "127.0.0.1", 0)
    port = server.sockets[0].getsockname()[1]

    async def client(name):
        reader, writer = await asyncio.open_connection("127.0.0.1", port)
        writer.write(name.encode())
        await writer.drain()
        reply = await reader.read(100)
        writer.close()
        return reply

    print(await asyncio.gather(*(client(f"task {i}") for i in range(3))))   # 3 connections, 1 thread
    server.close()
    await server.wait_closed()


asyncio.run(main())
```

```text
[b'TASK 0', b'TASK 1', b'TASK 2']
```

Here one thread serves three connections; `await reader.read(...)` yields control while there is no data. For mass connections (thousands and more) choose approach 2 or 3.

## Socket options

`setsockopt` and `getsockopt` tune behavior at the kernel level:

```python
import socket

s = socket.socket()
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY))           # Nagle's algorithm is on by default
s.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY) != 0)
s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
print(s.getsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR) != 0)
print(s.getsockopt(socket.SOL_SOCKET, socket.SO_TYPE) == socket.SOCK_STREAM, s.family.name)
s.close()
```

```text
0
True
True
True AF_INET
```

- `TCP_NODELAY` turns off [Nagle's algorithm](../03-tcp-and-udp/basics.en.md): small writes go out immediately, which matters for interactive protocols (it is on by default, that is, `TCP_NODELAY` equals 0).
- `SO_REUSEADDR` allows restarting a server while old connections are in `TIME_WAIT`.
- `SO_RCVBUF` and `SO_SNDBUF` set buffer sizes (they affect the TCP window).
- `SO_KEEPALIVE` turns on a liveness check of an idle connection.

## Best practices

- Always set timeouts for connecting and reading, and an overall deadline for a whole operation.
- Use `sendall` and read exactly the number of bytes needed; do not rely on read sizes.
- Close sockets in `with` or `finally`.
- Check for `b""` in `recv`.
- For many clients take `selectors` or `asyncio` rather than a thread per client.
- For existing protocols use existing libraries; sockets are for your own protocol and for understanding.

## Common mistakes

- ❌ One `recv(1024)` per message → ✅ framing and a read loop.
- ❌ A blocking socket in an event loop → ✅ `setblocking(False)` or an asynchronous API.
- ❌ No timeouts → ✅ a hang when the peer disappears without closing the connection.
- ❌ Catching only `ConnectionResetError` → ✅ catch `OSError`/`ConnectionError`: errors come in many kinds.

## Comparison with other tracks

- In [Python](../../../python/overview.en.md) `asyncio` is built on the same system multiplexing mechanisms; sockets and protocols are hidden there in `StreamReader` and `StreamWriter`.
- In [Linux](../../../linux/overview.en.md) socket state is visible with the `ss` and `netstat` commands, and limits (open files, `net.core.somaxconn`) are set through `ulimit` and `sysctl`.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2](../07-http2-http3/overview.en.md)

## Sources

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Python: asyncio streams](https://docs.python.org/3/library/asyncio-stream.html)
- [Python: Socket Programming HOWTO](https://docs.python.org/3/howto/sockets.html)

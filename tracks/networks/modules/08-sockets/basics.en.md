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
updated: 2026-12-09
---

# Socket programming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md) · **Time:** ~1.5 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)

## Sources

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: Socket Programming HOWTO](https://docs.python.org/3/howto/sockets.html)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)

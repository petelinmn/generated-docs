---
title: "Socket programming: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 08-sockets
part: 3
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Socket programming: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

The examples in this file were verified on Linux; error behavior (RST, `EADDRINUSE`, `SIGPIPE`) may differ on other operating systems.

## Under the hood

A socket is a file descriptor backed in the kernel by a connection structure and two buffers: a **send** buffer (data the application has already handed over but the receiver has not yet acknowledged) and a **receive** buffer (data that has arrived but the application has not read yet). `send` puts data into the send buffer and returns; the network stack transmits it on its own, matching the rate to the receiver's window and to [congestion control](../../overview.en.md). If the buffer is full, a blocking `send` waits, while a non-blocking one returns a partial result or `BlockingIOError`. `recv` takes data from the receive buffer; when it is empty, a blocking call waits.

For a listening socket the kernel keeps two queues: half-open handshakes (SYN received) and the **accept queue** of connections that are already established but not yet taken by `accept`. The `listen(backlog)` argument limits the second queue (the kernel additionally caps it with a system limit, `net.core.somaxconn` on Linux). If the application does not call `accept` fast enough, the queue overflows and new clients see delays or refusals.

Multiplexing works like this: the application registers descriptors in the kernel (`epoll` on Linux, `kqueue` on BSD and macOS, `IOCP` on Windows) and waits for events. Unlike `select`, which passes the whole set of descriptors to the kernel again on every call, `epoll` keeps the set in the kernel, so the cost of waiting does not grow linearly with the number of connections.

## Reference

### Main Python calls

| Call | Purpose |
|---|---|
| `socket.socket(family, type)` | create a socket (`AF_INET`, `AF_INET6`, `AF_UNIX`; `SOCK_STREAM`, `SOCK_DGRAM`) |
| `bind(addr)`, `listen(backlog)`, `accept()` | server side |
| `connect(addr)`, `socket.create_connection(addr, timeout)` | client side; the second call resolves the name itself and tries each address |
| `send`, `sendall`, `sendto` | sending (`send` — partially, `sendall` — completely) |
| `recv(n)`, `recvfrom(n)`, `recv_into(buf)` | receiving; `b""` is the end of the stream |
| `shutdown(how)` | half-close: `SHUT_RD`, `SHUT_WR`, `SHUT_RDWR` |
| `close()` | close the descriptor |
| `settimeout(t)`, `setblocking(flag)` | waiting mode |
| `getsockname()`, `getpeername()` | local and remote address |
| `socket.socketpair()` | a pair of connected sockets (handy for tests) |
| `socket.getaddrinfo(host, port)` | resolve names to addresses ([DNS](../04-dns/overview.en.md)) |

### Common options

| Option | Level | Purpose |
|---|---|---|
| `SO_REUSEADDR` | `SOL_SOCKET` | take an address while old connections are in `TIME_WAIT` |
| `SO_KEEPALIVE` | `SOL_SOCKET` | periodic liveness check of an idle connection |
| `SO_RCVBUF`, `SO_SNDBUF` | `SOL_SOCKET` | buffer sizes |
| `SO_LINGER` | `SOL_SOCKET` | what `close` does with unsent data |
| `TCP_NODELAY` | `IPPROTO_TCP` | turn off Nagle's algorithm |
| `IPV6_V6ONLY` | `IPPROTO_IPV6` | an IPv6 socket accepts IPv6 only |

### Typical errors

| Exception (errno) | When |
|---|---|
| `ConnectionRefusedError` (ECONNREFUSED) | nobody listens at the address (an RST came back for the SYN) |
| `ConnectionResetError` (ECONNRESET) | the peer reset the connection (RST) |
| `BrokenPipeError` (EPIPE) | writing to a connection the peer has closed |
| `TimeoutError` / `socket.timeout` | the timeout expired |
| `OSError` (EADDRINUSE) | the address and port are taken |
| `BlockingIOError` (EAGAIN) | a non-blocking operation is not possible yet |
| `socket.gaierror` | the name could not be resolved |

## Gotchas

### Closing with unread data sends an RST

If you close a socket whose receive buffer still holds unread data, the kernel sends not an ordinary close (FIN) but a reset (RST). The peer gets an error instead of the end of the stream, and data it has not yet read may be lost:

```python
import socket
import threading
import time

listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()


def server():
    conn, _ = listener.accept()
    time.sleep(0.2)                            # the client's data is already in our receive buffer
    conn.close()                               # closing with unread data makes the kernel send RST, not FIN


t = threading.Thread(target=server)
t.start()
client = socket.create_connection(listener.getsockname())
client.sendall(b"unread data")
time.sleep(0.5)
try:
    print(client.recv(10))
except ConnectionResetError:
    print("connection reset by peer")
t.join()
client.close()
listener.close()
```

```text
connection reset by peer
```

A typical case: a server replies with an error and closes the connection without having read the whole request, and the client sees "connection reset" instead of the reply. Read the request to the end, or use `shutdown(SHUT_WR)` and then wait for the end of the stream.

### Writing to a closed connection

```python
import socket

a, b = socket.socketpair()
b.close()                                     # the peer is gone
try:
    for _ in range(3):
        a.sendall(b"x" * 1000)                # the first send may succeed, a later one fails
except OSError as e:
    print(type(e).__name__, isinstance(e, BrokenPipeError))
```

```text
BrokenPipeError True
```

The first write may "slip through" (the data went into the buffer), and the error arrives on the next one. In C programs that do not handle the SIGPIPE signal the process may terminate; Python ignores this signal by default and raises an exception.

### Address in use

```python
import errno
import socket

first = socket.socket()
first.bind(("127.0.0.1", 0))
first.listen()
second = socket.socket()
try:
    second.bind(first.getsockname())           # the port is taken by an active listener
except OSError as e:
    print(errno.errorcode[e.errno])
first.close()
second.close()
```

```text
EADDRINUSE
```

Two active listeners cannot take the same port. `SO_REUSEADDR` helps with `TIME_WAIT` after a server restart, but not with a running neighbor.

### A timeout applies to a single call

```python
import socket
import threading
import time

a, b = socket.socketpair()


def trickle():
    for byte in b"hello":
        a.sendall(bytes([byte]))
        time.sleep(0.1)                        # one byte per 100 ms: 0.5 s in total


t = threading.Thread(target=trickle)
t.start()
b.settimeout(0.25)                             # the limit applies to each recv, not to the whole read
start = time.monotonic()
data = b""
while len(data) < 5:
    data += b.recv(5 - len(data))
print(data, "took longer than the timeout:", time.monotonic() - start > 0.25)
t.join()
```

```text
b'hello' took longer than the timeout: True
```

`settimeout(0.25)` did not stop a read lasting half a second: each `recv` got a byte before 0.25 s elapsed. You have to count the overall limit of the operation yourself (see [exercise 3](exercises.en.md)).

### Other

- `send` on a blocking socket can write only part of the data when interrupted by a signal; `sendall` repeats the call itself, but on error it does not tell you how many bytes have already gone out.
- `recv(n)` with a large `n` does not guarantee that all `n` bytes are returned; you need a loop.
- `accept` on a non-blocking socket takes one connection per call; in an event loop you must accept until `BlockingIOError`.
- A network failure (a cable, NAT) with no RST and no FIN goes unnoticed by a blocking `recv`: without a timeout or keepalive it waits forever.
- Small writes in a row plus [Nagle's algorithm and delayed acknowledgment](../03-tcp-and-udp/basics.en.md) cause delays on the order of tens of milliseconds: for interactive protocols enable `TCP_NODELAY` and coalesce writes.

## Trade-offs and alternatives

- **Threads vs asynchronous I/O**: threads are simpler but cost more memory and switching; `asyncio` scales to thousands of connections but needs asynchronous libraries and does not tolerate blocking calls in the loop.
- **A custom protocol on sockets vs an existing one** (HTTP, gRPC): custom gives control and minimal overhead, but you are responsible for framing, versions, security and diagnostics.
- **TCP vs UDP**: TCP gives reliability and ordering, UDP gives latency and control; QUIC ([HTTP/3](../07-http2-http3/overview.en.md)) builds reliability on top of UDP.
- **`epoll` vs `io_uring`** (Linux): `io_uring` reduces the number of system calls, but is more complex and suits especially loaded systems.

## Interview questions

**1. How does a listening socket differ from a connection socket?**

<details><summary>Answer</summary>

A listening socket accepts incoming connections (`accept`) and transfers no data itself. `accept` returns a new socket bound to a specific client, and the exchange goes through it.

</details>

**2. What does `recv` return at the end of the stream, and what does `send` on a closed socket mean?**

<details><summary>Answer</summary>

`recv` returns empty bytes (`b""`): the peer has closed its side. Writing to a connection the peer has closed leads to `BrokenPipeError` or `ConnectionResetError`.

</details>

**3. Why does one `send` not correspond to one `recv`?**

<details><summary>Answer</summary>

TCP is a stream of bytes with no boundaries: data may be split and merged on the way. You must define message boundaries yourself: a length prefix, a delimiter, a fixed size.

</details>

**4. What does `listen(backlog)` do?**

<details><summary>Answer</summary>

It switches the socket to listening mode and limits the queue of already established connections waiting for `accept` (the kernel additionally caps the value with a system limit).

</details>

**5. Why is `SO_REUSEADDR` needed?**

<details><summary>Answer</summary>

It lets you take an address and port while old connections on them are in `TIME_WAIT`: without it a server restart may fail with `EADDRINUSE`.

</details>

**6. What is a half-close and why use it?**

<details><summary>Answer</summary>

`shutdown(SHUT_WR)` tells the peer "no more data will come" (it receives the end of the stream), but leaves reading open. This is how a client finishes a request and still receives the reply.

</details>

**7. How do `select` and `epoll` differ?**

<details><summary>Answer</summary>

`select` receives the whole set of descriptors on every call and scans it, so the cost grows with the number of connections. `epoll` keeps the set in the kernel and returns only ready descriptors, so it scales to thousands of connections.

</details>

**8. (Trick) A server replied to a client with an error and immediately closed the socket, and the client got "connection reset" with no reply. Why?**

<details><summary>Answer</summary>

The server did not read the client's request to the end: closing a socket with unread data sends an RST instead of a FIN, and the reply the client had not yet read is lost. Read the request to the end, or call `shutdown(SHUT_WR)` and wait for the end of the stream.

</details>

**9. (Trick) `settimeout(5)` is set, yet reading 100 bytes from a slow sender takes a minute. Why did the timeout not fire?**

<details><summary>Answer</summary>

The timeout applies to each `recv` call separately: as long as bytes arrive more often than once in five seconds, no call expires. You must count the overall deadline yourself.

</details>

**10. How does a server serve 10,000 clients without 10,000 threads?**

<details><summary>Answer</summary>

Non-blocking sockets and multiplexing (`epoll`, `selectors`) or asynchronous I/O (`asyncio`): one thread waits for events and handles only the ready sockets.

</details>

**11. How do you find out that the peer has vanished without closing the connection?**

<details><summary>Answer</summary>

A blocking `recv` will not notice this on its own. You need a read timeout, application-protocol pings or `SO_KEEPALIVE`.

</details>

**12. What is `TCP_NODELAY` and when do you turn it on?**

<details><summary>Answer</summary>

It turns off Nagle's algorithm (accumulating small writes until an acknowledgment arrives): writes go out immediately. Turn it on for interactive protocols with small messages where latency matters.

</details>

## Cheat sheet

- Server: `socket → bind → listen → accept`; client: `socket → connect`. Port `0` is any free one.
- TCP is a byte stream: frame messages; read exactly N bytes in a loop; `sendall`.
- `recv` → `b""` = end of stream; `shutdown(SHUT_WR)` = half-close.
- Closing with unread data = RST. Writing to a closed connection = `BrokenPipeError`.
- A timeout is per call, not per operation. For many clients: `selectors` or `asyncio`.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [HTTP/2](../07-http2-http3/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Linux man: listen(2)](https://man7.org/linux/man-pages/man2/listen.2.html)
- [Linux man: epoll(7)](https://man7.org/linux/man-pages/man7/epoll.7.html)
- [Linux man: socket(7)](https://man7.org/linux/man-pages/man7/socket.7.html)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)

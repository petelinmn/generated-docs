---
title: "Quiz: socket programming"
lang: en
track: networks
kind: module
doc: quiz
slug: 08-sockets
part: 4
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: socket programming

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 In what order does a TCP server call functions?

- A) `connect`, `send`, `recv`
- B) `socket`, `bind`, `listen`, `accept`
- C) `listen`, `socket`, `accept`, `bind`
- D) `socket`, `connect`, `accept`

<details><summary>Answer</summary>

**B.** Create a socket, bind an address, start listening, accept connections. `connect` is called by the client.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `recv` return when the peer has closed its side of the connection?

- A) a `ConnectionError` exception
- B) `None`
- C) empty bytes `b""`
- D) zero bytes of the requested length

<details><summary>Answer</summary>

**C.** This is normal end of the stream, not an exception; a read loop must check for an empty result.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What will the code print?

```python
import socket

a, b = socket.socketpair()
a.sendall(b"last")
a.close()
print(b.recv(10), b.recv(10))
```

<details><summary>Answer</summary>

```text
b'last' b''
```

Data sent before the close can still be read, and the next read returns the end of the stream.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why specify port `0` when testing a server?

- A) port 0 speeds up the connection
- B) the OS picks a free port, and you can find it out with `getsockname`
- C) it turns TCP off
- D) port 0 is the standard HTTP port

<details><summary>Answer</summary>

**B.** This avoids conflicts with ports already in use and with parallel runs.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What will the code print?

```python
import socket

a, b = socket.socketpair()
a.sendall(b"ab")
a.sendall(b"cd")
print(b.recv(3), b.recv(3))
```

<details><summary>Answer</summary>

```text
b'abc' b'd'
```

TCP is a byte stream: the boundary between the two `sendall` calls is lost, and `recv(3)` returned as much as was asked for, with the remainder arriving on the next call.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which ways of defining message boundaries in TCP are valid?

- [ ] A) a length prefix
- [ ] B) a delimiter (for example `\n`)
- [ ] C) a fixed message size
- [ ] D) expecting one `send` to equal one `recv`

<details><summary>Answer</summary>

**A, B, C.** D is wrong: TCP does not preserve call boundaries.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does multiplexing (`selectors`) differ from a thread per client?

- A) it requires blocking sockets
- B) one thread waits for events from many sockets and handles only the ready ones
- C) it works only for UDP
- D) it encrypts traffic

<details><summary>Answer</summary>

**B.** The sockets are non-blocking and the event loop reacts to readiness: this is how one thread serves many connections.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `shutdown(SHUT_WR)` do?

- A) closes the socket completely
- B) tells the peer no more data will come, but leaves reading open
- C) turns off timeouts
- D) flushes the buffers

<details><summary>Answer</summary>

**B.** This is a half-close: the peer receives the end of the stream, and the reply can still be read.
→ [Basics](basics.en.md)

</details>

## 9. 🔴 Why does a server that closed a socket with unread data cause "connection reset" on the client?

- A) that is how UDP works
- B) the kernel sends an RST instead of a FIN if unread data remains in the receive buffer
- C) the client uses the wrong port
- D) the server did not call `listen`

<details><summary>Answer</summary>

**B.** Closing with unread data resets the connection, and the client may lose a reply it has not yet read.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"I set `sock.settimeout(5)`, so reading 1000 bytes is guaranteed to finish or raise an error within five seconds."

<details><summary>Answer</summary>

The timeout applies to each `recv` call separately. If the sender delivers one byte every four seconds, no call expires, and the read stretches over hours. You must compute the overall deadline yourself and reduce the timeout by the remaining time.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why can a server restart fail with `EADDRINUSE`, and how do you deal with it?

<details><summary>Answer</summary>

Closed connections stay in the `TIME_WAIT` state, and without `SO_REUSEADDR` the kernel does not let you take the same address. The `SO_REUSEADDR` option solves this, but it does not let you take a port that another process is listening on right now.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

A socket-based service started hanging under load: some clients get a reply with a long delay, and some get a dropped connection. What do you check?

<details><summary>Key points of the answer</summary>

- The accept queue (`backlog`, `somaxconn`): does the application call `accept` fast enough.
- The concurrency model: does one slow client block the shared loop, are there blocking calls in the event loop.
- Timeouts and an overall request deadline; handling of `b""` and `ConnectionError` errors.
- The open-file limit (`ulimit -n`), the number of sockets in `TIME_WAIT` and `CLOSE_WAIT` (`ss -s`).
- Closing with unread data (RST), `TCP_NODELAY` and delays caused by Nagle's algorithm.

</details>

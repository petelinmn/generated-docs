---
title: "TCP and UDP: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# TCP and UDP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 02](../02-ip-and-routing/basics.en.md) showed how a packet finds its way to a machine, but IP does not guarantee delivery and does not know which program to give data to. The transport layer adds ports and, in TCP, reliability. By the end of the module the reader can:

- explain the role of a port and of the four-tuple of a connection;
- write a TCP client and server and cope with a stream of bytes without message boundaries;
- describe the three-way handshake and the fields of the TCP header;
- choose between TCP and UDP.

## The model: a phone call and a postcard

**TCP** is like a phone call: first they connect (the **three-way handshake** — SYN, SYN-ACK, ACK), then they speak, hear confirmations and repeat what was misheard, and at the end hang up. It is a reliable ordered **stream of bytes**: what is sent arrives whole and in order, but there are no “message” boundaries in it. **UDP** is a postcard: sent without knowing whether it arrives, no connection, but minimal latency and the datagram boundaries are kept. A **port** is a 16-bit number of a program on a machine; a connection is uniquely defined by a four-tuple (source IP and port, destination IP and port), so thousands of clients connect to one port 443. A socket is a programming interface to the transport layer.

```mermaid
sequenceDiagram
  participant C as Client
  participant S as Server
  C->>S: SYN (seq=x)
  S->>C: SYN-ACK (seq=y, ack=x+1)
  C->>S: ACK (ack=y+1)
  C->>S: data
  S->>C: acknowledgement (ACK)
  C->>S: FIN
```

## Why it matters

A browser, mail and a database run on one machine; packets arrive at one IP address. The transport layer decides which program gets the data and (in the case of TCP) guarantees that the data arrives whole and in order.

## Ports

A **port** is a 16-bit number (0–65535). A server program listens on a well-known port (HTTP — 80, HTTPS — 443, DNS — 53), and a client gets a random ephemeral port from the kernel. A connection is uniquely identified by a four-tuple: source IP and port, destination IP and port. That is why thousands of clients connect to one port 443: each has its own four-tuple.

## TCP: a connection and a byte stream

The server creates a socket, binds it to an address (`bind`), starts listening (`listen`) and accepts connections (`accept`). The client connects (`connect`). After that both sides read and write bytes:

```python
import socket
import threading

srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
srv.bind(("127.0.0.1", 0))              # port 0: the OS picks a free port
srv.listen()
port = srv.getsockname()[1]

def serve():
    conn, addr = srv.accept()
    with conn:
        data = conn.recv(1024)
        conn.sendall(data.upper())

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
cli.sendall(b"hello tcp")
print(cli.recv(1024))
cli.close()
t.join()
srv.close()
```

```text
b'HELLO TCP'
```

If nobody listens on the port, `connect` is refused at once (an RST comes back for the SYN):

```python
import socket

s = socket.socket()
s.bind(("127.0.0.1", 0))
port = s.getsockname()[1]
s.close()                                # now nobody listens on this port
try:
    socket.create_connection(("127.0.0.1", port), timeout=2)
except ConnectionRefusedError as e:
    print(type(e).__name__)
```

```text
ConnectionRefusedError
```

## TCP knows no message boundaries

TCP is a byte stream. Two `send` calls do not have to become two `recv` calls. So you read in a loop until you have the needed number of bytes (or meet a delimiter):

```python
import socket
import threading

srv = socket.socket()
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]

def serve():
    conn, _ = srv.accept()
    with conn:
        conn.sendall(b"ab")
        conn.sendall(b"cd")              # two sends ...

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
buf = b""
while len(buf) < 4:                      # ... one byte stream: read until we have 4 bytes
    buf += cli.recv(4 - len(buf))
print(buf)
cli.close()
t.join()
srv.close()
```

```text
b'abcd'
```

## UDP: datagrams without guarantees

UDP sends separate messages (datagrams). There is no connection: you can send at once. If there is no receiver, the sender does not find out:

```python
import socket

s = socket.socket()
s.bind(("127.0.0.1", 0))
port = s.getsockname()[1]
s.close()                                # nobody listens on this port

u = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
print(u.sendto(b"nobody home", ("127.0.0.1", port)))   # no error, no answer
```

```text
11
```

`sendto` returned the number of bytes sent — but that only means "handed to the kernel", not "delivered".

## The three-way handshake

Before exchanging data the sides agree on initial sequence numbers:

1. client → server: **SYN** (seq = x);
2. server → client: **SYN-ACK** (seq = y, ack = x + 1);
3. client → server: **ACK** (ack = y + 1).

This is what a TCP header looks like in bytes (the checksum is zero for brevity):

```python
import struct

def tcp_header(sport, dport, seq, ack, flags, window):
    offset = 5 << 4                                   # header length: 5 words of 4 bytes
    return struct.pack("!HHIIBBHHH", sport, dport, seq, ack, offset, flags, window, 0, 0)

FIN, SYN, RST, PSH, ACK = 0x01, 0x02, 0x04, 0x08, 0x10
syn = tcp_header(52000, 80, 1000, 0, SYN, 65535)
print(len(syn), syn.hex())

def parse(h):
    sport, dport, seq, ack, off, flags, win, csum, urg = struct.unpack("!HHIIBBHHH", h[:20])
    names = [n for n, b in (("FIN", FIN), ("SYN", SYN), ("RST", RST), ("PSH", PSH), ("ACK", ACK)) if flags & b]
    return sport, dport, seq, ack, (off >> 4) * 4, names, win

print(parse(syn))
synack = tcp_header(80, 52000, 5000, 1001, SYN | ACK, 65535)
print(parse(synack))
```

```text
20 cb200050000003e8000000005002ffff00000000
(52000, 80, 1000, 0, 20, ['SYN'], 65535)
(80, 52000, 5000, 1001, 20, ['SYN', 'ACK'], 65535)
```

The acknowledgement `ack = x + 1` means "I expect the byte numbered x + 1": the SYN itself takes one number.

## Reliability in one picture

The sender numbers the bytes, the receiver acknowledges "I got everything up to such-and-such number". No acknowledgement — the sender repeats the segment. Details are in the [advanced theory](advanced.en.md).

## Beginner mistakes

- ❌ Assuming one `send` corresponds to one `recv` → ✅ read in a loop, introduce your own message boundaries (length, delimiter).
- ❌ Using `send` without checking how many bytes were sent → ✅ `sendall` or check the result.
- ❌ Thinking a UDP `sendto` delivered the data → ✅ UDP acknowledges nothing.

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`socket`, `struct`, `threading`). Run: `python app.py`. The server and the client run in one process on the address `127.0.0.1`, the port is chosen by the kernel.

## A scenario: a message protocol over TCP and a comparison with UDP

A client sends three messages of different length (3, 14 and 100,000 bytes) to a server, and the server answers each with the same text in upper case. Since TCP is a stream of bytes without message boundaries, a four-byte length precedes each message. Then the same sizes are checked on UDP, where the message boundary is kept but there are no delivery guarantees.

`app.py`:

```python
import socket
import struct
import threading

def recv_exact(sock, n):
    """Read exactly n bytes; TCP may deliver them in any number of pieces."""
    buf = b""
    while len(buf) < n:
        chunk = sock.recv(n - len(buf))
        if not chunk:
            raise ConnectionError("peer closed before the message ended")
        buf += chunk
    return buf

def send_msg(sock, payload):
    sock.sendall(struct.pack("!I", len(payload)) + payload)   # 4-byte length prefix

def recv_msg(sock):
    (length,) = struct.unpack("!I", recv_exact(sock, 4))
    return recv_exact(sock, length)

# --- TCP: a framed echo server -------------------------------------------
srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]
seen = []

def serve():
    conn, _ = srv.accept()
    with conn:
        try:
            while True:
                msg = recv_msg(conn)
                seen.append(msg)
                send_msg(conn, msg.upper())
        except ConnectionError:
            pass                                   # client closed: end of stream

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
for text in (b"one", b"second message", b"x" * 100_000):
    send_msg(cli, text)
replies = [recv_msg(cli) for _ in range(3)]
cli.close()
t.join()
srv.close()
print("server saw", [len(m) for m in seen], "bytes per message")
print("replies:", replies[0], replies[1], len(replies[2]))

# --- UDP: boundaries are kept, size limits and losses are not hidden -----
rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
for d in (b"hello", b"abc", b"seven!!"):
    tx.sendto(d, rx.getsockname())
print("three sends, three receives:", [len(rx.recvfrom(1024)[0]) for _ in range(3)])

tx.sendto(b"0123456789", rx.getsockname())
print("small buffer cuts a datagram:", rx.recvfrom(4)[0])

try:
    tx.sendto(b"x" * 70_000, rx.getsockname())
except OSError as e:
    print("datagram over 65507 bytes:", type(e).__name__)
```

```text
server saw [3, 14, 100000] bytes per message
replies: b'ONE' b'SECOND MESSAGE' 100000
three sends, three receives: [5, 3, 7]
small buffer cuts a datagram: b'0123'
datagram over 65507 bytes: OSError
```

### Walkthrough

- The server saw three messages of the right length (`[3, 14, 100000]`), though 100,000 bytes do not fit in one segment and TCP passes them in portions. The function `recv_exact` reads in a loop until it collects the given number of bytes: `recv` returns as much as has arrived and may return less than requested.
- The length prefix turns a stream into a sequence of messages: first 4 bytes of length are read, then that many bytes of the body. Another way is a delimiter (like the newline in HTTP/1.1); the choice depends on whether the delimiter can occur in the data.
- When the client closes the connection, `recv` returns an empty string: `recv_exact` turns it into `ConnectionError`, and the server ends the loop. For TCP an empty result means the end of the stream.
- UDP keeps boundaries: three sends — three receives with lengths `[5, 3, 7]`. But a receive buffer smaller than the datagram cuts it without an error (`b'0123'`), and a datagram larger than 65,507 bytes is rejected (`OSError`). If there is no receiver or a packet is lost, the sender learns nothing: reliability in UDP is the task of the application.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| web, APIs, databases, mail | TCP: reliability and order | UDP without own reliability |
| a DNS query, measurements, games, video calls | UDP: low latency, a loss is tolerable | TCP: waiting for a retransmission hurts |
| passing messages over TCP | a length prefix or a delimiter | “one `send` = one `recv`” |
| reliability over UDP, less latency at setup | QUIC ([module 07](../07-http2-http3/overview.en.md)) | own retransmissions without experience |
| broadcasting in a network | UDP (broadcast, multicast) | TCP: point-to-point only |
| limiting the sending speed | congestion control ([module 10](../10-congestion-control/overview.en.md)) | sending without regard to the network |

Comparison with analogues: TCP gives reliability at the price of connection setup (one exchange) and waiting for retransmissions on a loss: one lost segment delays all the following ones (head-of-line blocking). UDP is faster at the start and does not delay, but retransmissions, order and congestion protection are left to the application. QUIC builds a reliable transport over UDP and avoids some TCP limitations. More about the socket API is in [module 08](../08-sockets/overview.en.md), about protocols over TCP in [HTTP](../05-http/overview.en.md).

## Try it yourself

1. Remove the `accept` call on the server side (do not accept the connection) and connect the client. Does `connect` succeed?
2. Send an empty datagram `b""` over UDP. What does `recvfrom` return?
3. Remove the length prefix and read `recv(1024)` without a loop. What can go wrong?

<details>
<summary>Answers</summary>

1. Yes: the handshake is done by the kernel, and the connection is put in the waiting queue (backlog). Data waits until the application calls `accept`; so “connected” does not mean “the server is handling it”.
2. `b''` and an address: an empty datagram is valid and announces itself. In TCP an empty result of `recv` means something quite different — the connection is closed.
3. The size of a portion does not match the size of a message: two messages may merge into one portion and a large one may split into several. The result depends on timing, so a program may work in tests and break under load.

</details>

## Summary

- A port chooses the program; a connection is defined by a four-tuple of addresses and ports.
- TCP is a reliable ordered stream of bytes without message boundaries: boundaries are introduced by the application (length, delimiter).
- A connection starts with a three-way handshake (SYN, SYN-ACK, ACK); an empty `recv` means the end of the stream.
- UDP keeps datagram boundaries but does not guarantee delivery, order and receive size.
- The choice between TCP and UDP is a choice between reliability and latency.

**Next:** how human names turn into addresses — DNS — is in [module 04](../04-dns/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md)

## Sources

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 768: User Datagram Protocol](https://www.rfc-editor.org/rfc/rfc768)
- [Python: the socket module](https://docs.python.org/3/library/socket.html)

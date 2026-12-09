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
updated: 2026-12-09
---

# TCP and UDP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md) · **Time:** ~1.5 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md)

## Sources

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 768: User Datagram Protocol](https://www.rfc-editor.org/rfc/rfc768)
- [Python: the socket module](https://docs.python.org/3/library/socket.html)

---
title: "TCP and UDP"
lang: en
track: networks
kind: module
doc: overview
slug: 03-tcp-and-udp
part: 1
levels: [1, 2, 3, 4]
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TCP and UDP

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

IP delivers packets to machines, while the **transport layer** delivers data to the right program: a program's address is a **port**. There are two main protocols. **TCP** builds a reliable, ordered byte stream on top of unreliable IP: it acknowledges receipt, repeats what was lost and keeps the sender from overwhelming the receiver. **UDP** adds almost nothing to IP: separate datagrams without guarantees, but without connection setup delays.

## Key ideas

- A connection is identified by a four-tuple: source address and port, destination address and port.
- TCP sets up a connection with a **three-way handshake** (SYN, SYN-ACK, ACK) and closes it with FIN exchanges.
- TCP reliability is built on **sequence numbers** and **acknowledgements**; lost data is repeated after a timeout or on the receiver's signals.
- The **window** limits the amount of unacknowledged data (flow control); the maximum speed depends on the window and the RTT.
- TCP is a **byte stream** with no message boundaries: two `send` calls may arrive as one `recv`, and vice versa.
- UDP preserves datagram boundaries but guarantees neither delivery nor order.
- UDP is chosen when speed or custom reliability logic matters: DNS, games, streaming video, QUIC.

## Minimal example

```python
import socket
import threading

srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
srv.bind(("127.0.0.1", 0))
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

## When to use and when not

- ✅ TCP — when completeness and order matter: the web, mail, databases, file transfer.
- ✅ UDP — when losses are acceptable or reliability is built higher up: DNS queries, voice, games, QUIC.
- ❌ Do not hand-roll on UDP everything TCP already does without a reason: a ready implementation is more reliable.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | ports, TCP and UDP on sockets, handshake, byte stream |
| [2. Advanced](advanced.en.md) | window and speed, retransmission, states and TIME_WAIT, Nagle's algorithm, reliability over UDP |
| [3. Expert](expert.en.md) | TCP and UDP headers, options, states, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 03-tcp-and-udp level 5` |
| 6. Tests | not generated yet — `/learn networks 03-tcp-and-udp level 6` |

## Related materials

- Prerequisites: [Layers and models](../01-layers-and-model/overview.en.md), [IP, subnets and routing](../02-ip-and-routing/overview.en.md)
- Next: [DNS](../04-dns/overview.en.md); [HTTP](../05-http/overview.en.md), [socket programming](../08-sockets/overview.en.md) and [congestion control](../10-congestion-control/overview.en.md) (in the [track](../../overview.en.md) roadmap); [troubleshooting and network security](../12-troubleshooting-and-security/overview.en.md)
- In other tracks: [operating systems](../../../operating-systems/overview.en.md), [Linux](../../../linux/overview.en.md), [Python](../../../python/overview.en.md)

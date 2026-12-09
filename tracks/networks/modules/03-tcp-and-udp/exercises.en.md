---
title: "Exercises: TCP and UDP"
lang: en
track: networks
kind: module
doc: exercises
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: TCP and UDP

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Parse a TCP header

**Task:** write `parse_tcp(h)` that prints the ports, numbers, flags, window and header length from the first 20 bytes of a header. Test it on two handshake segments: `cb200050000003e8000000005002ffff00000000` and `0050cb2000001388000003e95012ffff00000000`.

**Expected result:**

```text
52000 -> 80 seq=1000 ack=0 flags=SYN window=65535 header=20
80 -> 52000 seq=5000 ack=1001 flags=SYN|ACK window=65535 header=20
```

<details><summary>Hint</summary>

The format is `"!HHIIBBHHH"`; the header length is the high 4 bits of the offset byte times 4. Flags: FIN=1, SYN=2, RST=4, PSH=8, ACK=16.

</details>

<details><summary>Solution</summary>

```python
import struct


def parse_tcp(h):
    sport, dport, seq, ack, off, flags, win, _, _ = struct.unpack("!HHIIBBHHH", h[:20])
    names = [n for n, b in (("FIN", 1), ("SYN", 2), ("RST", 4), ("PSH", 8), ("ACK", 16)) if flags & b]
    return f"{sport} -> {dport} seq={seq} ack={ack} flags={'|'.join(names)} window={win} header={(off >> 4) * 4}"


print(parse_tcp(bytes.fromhex("cb200050000003e8000000005002ffff00000000")))
print(parse_tcp(bytes.fromhex("0050cb2000001388000003e95012ffff00000000")))
```

```text
52000 -> 80 seq=1000 ack=0 flags=SYN window=65535 header=20
80 -> 52000 seq=5000 ack=1001 flags=SYN|ACK window=65535 header=20
```

In the server's reply `ack = 1001` is the client's seq plus one (the SYN takes a number).

</details>

## 2. 🟡 Message boundaries over TCP

**Task:** implement `send_msg` and `recv_msg`: every message is preceded by 4 bytes of length (big-endian). Test on three messages, including an empty one. Reading must tolerate data arriving in pieces.

**Expected result:**

```text
[b'first', b'', b'third message']
```

<details><summary>Hint</summary>

Write a helper `recv_exact(sock, n)` that reads in a loop until it has n bytes and raises an error if the connection closed earlier.

</details>

<details><summary>Solution</summary>

```python
import socket
import struct
import threading


def send_msg(sock, payload: bytes):
    sock.sendall(struct.pack("!I", len(payload)) + payload)      # 4-byte length prefix


def recv_exact(sock, n):
    buf = b""
    while len(buf) < n:
        chunk = sock.recv(n - len(buf))
        if not chunk:
            raise ConnectionError("connection closed")
        buf += chunk
    return buf


def recv_msg(sock):
    (length,) = struct.unpack("!I", recv_exact(sock, 4))
    return recv_exact(sock, length)


srv = socket.socket()
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]
received = []


def serve():
    conn, _ = srv.accept()
    with conn:
        for _ in range(3):
            received.append(recv_msg(conn))


t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
for m in (b"first", b"", b"third message"):
    send_msg(cli, m)
cli.close()
t.join()
srv.close()
print(received)
```

```text
[b'first', b'', b'third message']
```

The length at the start turns a byte stream into a stream of messages; `recv_exact` hides the "pieces" from the rest of the code.

</details>

## 3. 🔴 Reliable transfer over UDP

**Task:** implement stop-and-wait over UDP on loopback: the sender numbers messages, waits for an acknowledgement with a 50 ms timeout and retransmits if it is missing; the receiver acknowledges every datagram and ignores duplicates. For testing, the first attempt of every message is "lost" (not sent). Print the received messages and the number of attempts.

**Expected result:**

```text
[b'a', b'b', b'c'] 6
```

<details><summary>Hint</summary>

The message number is the first byte of the datagram. The receiver sends the same byte back. A duplicate is recognised by whether the number equals the count of messages already accepted.

</details>

<details><summary>Solution</summary>

```python
import socket
import threading


def reliable_send(messages, addr, drop_first_attempt=True, timeout=0.05):
    """Stop-and-wait over UDP. For the demo, the first attempt of every message is deliberately 'lost'."""
    tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    tx.settimeout(timeout)
    attempts = 0
    for seq, msg in enumerate(messages):
        tries = 0
        while True:
            tries += 1
            attempts += 1
            if not (drop_first_attempt and tries == 1):          # simulated loss
                tx.sendto(bytes([seq]) + msg, addr)
            try:
                ack, _ = tx.recvfrom(10)
                if ack == bytes([seq]):
                    break
            except socket.timeout:
                continue                                          # retransmit
    tx.close()
    return attempts


rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
rx.settimeout(2)
got = []


def receiver(n):
    while len(got) < n:
        data, src = rx.recvfrom(100)
        seq = data[0]
        rx.sendto(bytes([seq]), src)                              # ACK
        if len(got) == seq:                                       # ignore duplicates
            got.append(data[1:])


t = threading.Thread(target=receiver, args=(3,))
t.start()
attempts = reliable_send([b"a", b"b", b"c"], rx.getsockname())
t.join()
print(got, attempts)
```

```text
[b'a', b'b', b'c'] 6
```

Six attempts for three messages: each needed one retransmission. The scheme is correct but slow — one message per RTT; real protocols send a window of messages at once.

</details>

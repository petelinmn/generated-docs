---
title: "Quiz: TCP and UDP"
lang: en
track: networks
kind: module
doc: quiz
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: TCP and UDP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What uniquely identifies a TCP connection?

- A) only the destination port
- B) source IP and port, destination IP and port
- C) only the IP addresses
- D) MAC addresses

<details><summary>Answer</summary>

**B.** The four-tuple of addresses and ports. That is why thousands of clients connect to one port 443: each has its own four-tuple.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens when you connect over TCP to a port nobody listens on?

- A) the connection hangs forever
- B) an RST arrives and connect fails with a refusal at once
- C) the data is delivered later
- D) the connection is established but the data is lost

<details><summary>Answer</summary>

**B.** The kernel answers the SYN with an RST; in Python that is `ConnectionRefusedError`. (If a firewall silently drops the packets, you get a timeout instead.)
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does this code print?

```python
import socket
import threading

srv = socket.socket()
srv.bind(("127.0.0.1", 0))
srv.listen()

def serve():
    conn, _ = srv.accept()
    with conn:
        conn.sendall(b"ab")
        conn.sendall(b"cd")

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(srv.getsockname())
buf = b""
while len(buf) < 4:
    buf += cli.recv(4 - len(buf))
print(buf)
cli.close()
t.join()
srv.close()
```

<details><summary>Answer</summary>

```text
b'abcd'
```

TCP is a byte stream: the loop collects exactly four bytes regardless of how many segments they arrived in.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which segments make up the three-way handshake?

- A) SYN, ACK, FIN
- B) SYN, SYN-ACK, ACK
- C) SYN, ACK, ACK
- D) ACK, SYN, FIN

<details><summary>Answer</summary>

**B.** The client sends a SYN, the server answers with a SYN-ACK, the client confirms with an ACK.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is the maximum speed of one TCP connection with a 65535-byte window and a 50 ms RTT?

- A) about 10.5 Mbit/s
- B) about 105 Mbit/s
- C) 1 Gbit/s
- D) unlimited

<details><summary>Answer</summary>

**A.** `65535 × 8 / 0.05` ≈ 10.5 Mbit/s regardless of link width. Fast links need window scaling.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does this code print?

```python
def go_back_n(n_packets, window, lost):
    base, log, lost = 0, [], set(lost)
    while base < n_packets:
        sent = list(range(base, min(base + window, n_packets)))
        log.append(sent)
        acked = base
        for p in sent:
            if p in lost:
                lost.discard(p)
                break
            acked = p + 1
        base = acked
    return log

print(go_back_n(6, 3, {1}))
```

<details><summary>Answer</summary>

```text
[[0, 1, 2], [1, 2, 3], [4, 5]]
```

Packet 1 is lost: the window moves up to it, so 1 and 2 are sent again.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select all correct statements

- [ ] A) TCP acknowledgements are cumulative: `ack = N` means "everything up to N−1 received"
- [ ] B) Nagle's algorithm is on by default
- [ ] C) UDP retransmits lost datagrams
- [ ] D) If the read buffer is smaller than a UDP datagram, the remainder is discarded

<details><summary>Answer</summary>

**A, B, D.** C is wrong: UDP retransmits nothing.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `TIME_WAIT` for?

- A) to save memory
- B) so that delayed packets of the old connection do not enter a new one and the last ACK can be repeated
- C) for encryption
- D) for measuring RTT

<details><summary>Answer</summary>

**B.** The side that closed first waits twice the maximum segment lifetime.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does this code print?

```python
import socket

rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
tx.sendto(b"two22", rx.getsockname())
print(rx.recvfrom(3)[0])
```

<details><summary>Answer</summary>

```text
b'two'
```

A 3-byte buffer is smaller than the datagram: the remainder `22` is discarded without an error.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Find the bug

```python
data = conn.recv(4)
length = int.from_bytes(data, "big")
```

The author reads a 4-byte message length (`conn` is an accepted TCP connection).

<details><summary>Answer</summary>

`recv(4)` may return fewer than four bytes: TCP does not guarantee that boundaries coincide. A `recv_exact` loop is needed that reads up to the required number of bytes and raises an error if the connection closes earlier.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Open question

A service answers small requests with a delay of about 40 ms even though the network is fast. What do you suspect and how will you check?

<details><summary>Key points of a good answer</summary>

- The interaction of Nagle's algorithm and the receiver's delayed acknowledgements.
- Check: whether `TCP_NODELAY` is set on the client and server; a traffic capture (pauses before the reply).
- Fix: enable `TCP_NODELAY`, do not send the request and body as separate small writes (assemble them into one call).

</details>

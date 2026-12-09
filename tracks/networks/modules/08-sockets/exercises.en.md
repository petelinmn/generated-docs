---
title: "Exercises: socket programming"
lang: en
track: networks
kind: module
doc: exercises
slug: 08-sockets
part: 4
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: socket programming

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 A line reader

**Task:** write a class `LineReader(sock)` with a method `readline()` that returns the next line (without the newline character) regardless of how the bytes are split across reads. At the end of the stream return `None`; an incomplete last line is discarded. Test it on a socket where the sender sends `he`, `llo\nwor`, `ld\nend` in pieces.

**Expected result:**

```text
b'hello' b'world' None
```

<details><summary>Hint</summary>

Keep a buffer: while it has no `\n`, call `recv` and append. Split a line off with `partition(b"\n")`. An empty `recv` result is the end of the stream.

</details>

<details><summary>Solution</summary>

```python
import socket
import time
import threading


class LineReader:
    """Reads newline-terminated messages from a stream socket, however the bytes are split into chunks."""

    def __init__(self, sock):
        self.sock, self.buffer = sock, b""

    def readline(self):
        while b"\n" not in self.buffer:
            chunk = self.sock.recv(4096)
            if not chunk:                      # EOF: no complete line is left
                return None
            self.buffer += chunk
        line, _, self.buffer = self.buffer.partition(b"\n")
        return line


a, b = socket.socketpair()


def writer():
    for piece in (b"he", b"llo\nwor", b"ld\nend"):
        a.sendall(piece)
        time.sleep(0.05)                       # each piece arrives separately
    a.close()


t = threading.Thread(target=writer)
t.start()
reader = LineReader(b)
print(reader.readline(), reader.readline(), reader.readline())
t.join()
```

```text
b'hello' b'world' None
```

The tail `end` with no newline stayed in the buffer: there is no complete line.

</details>

## 2. 🟡 A threaded server with a shared counter

**Task:** write a server that accepts 5 clients and serves each in its own thread; each client sends 10 `ping` requests and gets `ok`. The server counts the total number of requests in one variable. Print the total (it must be 50) and make sure there is no data race.

**Expected result:**

```text
50
```

<details><summary>Hint</summary>

Update the shared counter inside `with lock:`. Start the handler threads from the `accept` loop, and at the end wait for all of them with `join`.

</details>

<details><summary>Solution</summary>

```python
import socket
import threading

total = 0
lock = threading.Lock()


def handle(conn):
    global total
    with conn:
        while data := conn.recv(16):
            with lock:                          # many threads update one counter
                total += len(data.split())
            conn.sendall(b"ok")


listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
workers = []


def accept_loop(n):
    for _ in range(n):
        conn, _ = listener.accept()
        w = threading.Thread(target=handle, args=(conn,))
        w.start()
        workers.append(w)


def client():
    with socket.create_connection(listener.getsockname()) as c:
        for _ in range(10):
            c.sendall(b"ping")
            c.recv(2)


acceptor = threading.Thread(target=accept_loop, args=(5,))
acceptor.start()
clients = [threading.Thread(target=client) for _ in range(5)]
for c in clients:
    c.start()
for c in clients:
    c.join()
acceptor.join()
for w in workers:
    w.join()
print(total)
listener.close()
```

```text
50
```

Without the lock the operation `total += …` is not atomic, and the counter could end up below 50.

</details>

## 3. 🔴 An overall read deadline

**Task:** write `recv_exact_deadline(sock, n, timeout)` that reads exactly `n` bytes but fails if the **total** time exceeds `timeout`, even when individual bytes keep arriving. Test it on a slow sender (one byte every 0.1 s): a 0.25 s limit must fire, a 2 s limit must not.

**Expected result:**

```text
gave up before all 5 bytes arrived
b'hello'
```

<details><summary>Hint</summary>

Remember the deadline moment (`time.monotonic() + timeout`). Before each `recv` compute the remaining time and pass it to `settimeout`; if it is not positive, raise `TimeoutError`.

</details>

<details><summary>Solution</summary>

```python
import socket
import threading
import time


def recv_exact_deadline(sock, n, timeout):
    """Read exactly n bytes, but give up when the *total* time exceeds `timeout` seconds."""
    deadline = time.monotonic() + timeout
    data = b""
    while len(data) < n:
        remaining = deadline - time.monotonic()
        if remaining <= 0:
            raise TimeoutError(f"got {len(data)} of {n} bytes")
        sock.settimeout(remaining)
        chunk = sock.recv(n - len(data))
        if not chunk:
            raise ConnectionError("closed early")
        data += chunk
    return data


def trickle(sock):
    for byte in b"hello":
        sock.sendall(bytes([byte]))
        time.sleep(0.1)                        # a slow sender: one byte per 100 ms


for limit in (0.25, 2.0):
    a, b = socket.socketpair()
    t = threading.Thread(target=trickle, args=(a,))
    t.start()
    try:
        print(recv_exact_deadline(b, 5, limit))
    except TimeoutError as e:
        print("gave up before all 5 bytes arrived")
    t.join()
```

```text
gave up before all 5 bytes arrived
b'hello'
```

Each `recv` gets not the whole timeout but what remains of the overall time, so the total time is bounded.

</details>

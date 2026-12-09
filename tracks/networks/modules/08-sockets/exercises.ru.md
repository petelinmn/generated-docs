---
title: "Упражнения: программирование сокетов"
lang: ru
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

# Упражнения: программирование сокетов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Читатель строк

**Задача:** напиши класс `LineReader(sock)` с методом `readline()`, который возвращает очередную строку (без символа перевода строки) независимо от того, как байты разбиты на чтения. В конце потока верни `None`; неполная последняя строка отбрасывается. Проверь на сокете, куда отправитель кусками шлёт `he`, `llo\nwor`, `ld\nend`.

**Ожидаемый результат:**

```text
b'hello' b'world' None
```

<details><summary>Подсказка</summary>

Держи буфер: пока в нём нет `\n`, читай `recv` и дописывай. Строку отдели через `partition(b"\n")`. Пустой результат `recv` — конец потока.

</details>

<details><summary>Решение</summary>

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

Хвост `end` без перевода строки так и остался в буфере: полной строки нет.

</details>

## 2. 🟡 Сервер с потоками и общим счётчиком

**Задача:** напиши сервер, который принимает 5 клиентов и обслуживает каждого в отдельном потоке; каждый клиент шлёт 10 запросов `ping` и получает `ok`. Сервер считает общее число запросов в одной переменной. Выведи итог (должно быть 50) и убедись, что нет гонки данных.

**Ожидаемый результат:**

```text
50
```

<details><summary>Подсказка</summary>

Обновляй общий счётчик внутри `with lock:`. Потоки-обработчики запускай из цикла `accept`, а в конце дождись всех через `join`.

</details>

<details><summary>Решение</summary>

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

Без блокировки операция `total += …` не атомарна, и счётчик мог бы оказаться меньше 50.

</details>

## 3. 🔴 Общий дедлайн чтения

**Задача:** напиши `recv_exact_deadline(sock, n, timeout)`, которая читает ровно `n` байтов, но завершается ошибкой, если **общее** время превысило `timeout`, даже когда отдельные байты продолжают приходить. Проверь на медленном отправителе (по байту раз в 0,1 с): лимит 0,25 с должен сработать, лимит 2 с — нет.

**Ожидаемый результат:**

```text
gave up before all 5 bytes arrived
b'hello'
```

<details><summary>Подсказка</summary>

Запомни момент дедлайна (`time.monotonic() + timeout`). Перед каждым `recv` вычисляй оставшееся время и передавай его в `settimeout`; если оно не положительное — выбрасывай `TimeoutError`.

</details>

<details><summary>Решение</summary>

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

Каждый `recv` получает не весь таймаут, а остаток от общего времени, поэтому суммарное время ограничено.

</details>

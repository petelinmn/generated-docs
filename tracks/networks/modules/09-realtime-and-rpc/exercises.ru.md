---
title: "Упражнения: обмен в реальном времени и RPC"
lang: ru
track: networks
kind: module
doc: exercises
slug: 09-realtime-and-rpc
part: 4
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: обмен в реальном времени и RPC

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

Для упражнения 2 нужна функция `parse_sse` из [основ](basics.ru.md):

```python
def parse_sse(text):
    """Yield events from a text/event-stream body; an event ends at a blank line."""
    event, data, last_id = "message", [], None
    for line in text.split("\n"):
        if line == "":
            if data:                                   # blank line dispatches the event
                yield {"event": event, "data": "\n".join(data), "id": last_id}
            event, data = "message", []
        elif line.startswith(":"):
            continue                                   # comment, often used as keep-alive
        else:
            field, _, value = line.partition(":")
            value = value[1:] if value.startswith(" ") else value
            if field == "data":
                data.append(value)
            elif field == "event":
                event = value
            elif field == "id":
                last_id = value                        # stays for later events
    # an event without a final blank line is NOT dispatched

```

## 1. 🟢 Ответ на апгрейд до WebSocket

**Задача:** напиши функцию `upgrade_response(raw_request)`, которая из текста HTTP-запроса достаёт `Sec-WebSocket-Key` (имена заголовков регистронезависимы) и возвращает строку ответа `101` с правильным `Sec-WebSocket-Accept`. Проверь на запросе с заголовками `UPGRADE` и `sec-websocket-key` в разном регистре.

**Ожидаемый результат:**

```text
Sec-WebSocket-Accept: s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
```

<details><summary>Подсказка</summary>

Разбей запрос по `\r\n`, каждую строку заголовка — через `partition(":")`, имя приведи к нижнему регистру. Ответ: SHA-1 от ключа и константы `258EAFA5-E914-47DA-95CA-C5AB0DC85B11`, затем base64.

</details>

<details><summary>Решение</summary>

```python
import base64
import hashlib

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"


def upgrade_response(raw_request):
    headers = {}
    for line in raw_request.split("\r\n")[1:]:
        name, sep, value = line.partition(":")
        if sep:
            headers[name.strip().lower()] = value.strip()      # header names are case-insensitive
    key = headers["sec-websocket-key"]
    accept = base64.b64encode(hashlib.sha1((key + GUID).encode()).digest()).decode()
    return ("HTTP/1.1 101 Switching Protocols\r\n"
            "Upgrade: websocket\r\nConnection: Upgrade\r\n"
            f"Sec-WebSocket-Accept: {accept}\r\n\r\n")


request = ("GET /chat HTTP/1.1\r\nHost: example.com\r\nUPGRADE: websocket\r\n"
           "Connection: Upgrade\r\nsec-websocket-key: dGhlIHNhbXBsZSBub25jZQ==\r\n"
           "Sec-WebSocket-Version: 13\r\n\r\n")
print(upgrade_response(request).splitlines()[3])
```

```text
Sec-WebSocket-Accept: s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
```

</details>

## 2. 🟡 Потоковый разбор SSE

**Задача:** напиши класс `SSEReader` с методом `feed(chunk)`, который принимает куски текста произвольного размера (как они приходят из сокета) и возвращает данные событий, завершённых к этому моменту. Неполное событие должно дождаться следующих кусков.

**Ожидаемый результат:**

```text
[] ['one'] ['two', 'three']
```

<details><summary>Подсказка</summary>

Копи текст в буфере. Всё до последней пустой строки (`\n\n`) — готовые события, остаток оставь в буфере. Готовую часть отдай в `parse_sse`.

</details>

<details><summary>Решение</summary>

```python


class SSEReader:
    """Feed arbitrary chunks, get events as soon as their blank line arrives."""

    def __init__(self):
        self.buffer = ""

    def feed(self, chunk):
        self.buffer += chunk
        head, sep, tail = self.buffer.rpartition("\n\n")     # complete events end with a blank line
        if not sep:
            return []
        self.buffer = tail                                    # keep the unfinished remainder
        return [e["data"] for e in parse_sse(head + "\n\n")]


reader = SSEReader()
print(reader.feed("data: one\n"), reader.feed("\ndata: tw"), reader.feed("o\n\ndata: three\n\n"))
```

```text
[] ['one'] ['two', 'three']
```

Вызовы `feed` разрезают поток в произвольных местах: `"data: tw"` и `"o\n\n…"` склеиваются в одно событие.

</details>

## 3. 🔴 RPC-клиент с таймаутами

**Задача:** напиши клиент, который отправляет вызовы с `id` по одному соединению, а ответы разбирает отдельный поток-читатель и пробуждает ждущий вызов. Метод `call(method, params, timeout)` должен выбрасывать `TimeoutError` и **удалять** вызов из таблицы ожидающих, чтобы поздний ответ не оставил мусор. Проверь на быстром вызове и на медленном (0,5 с) с таймаутом 0,1 с.

**Ожидаемый результат:**

```text
FAST
slow timed out | pending: 0
```

<details><summary>Подсказка</summary>

Таблица `pending: id → (Event, результат)` под блокировкой. Читатель убирает запись по `id` и делает `event.set()`. При таймауте вызывающий сам убирает запись; поздний ответ с неизвестным `id` просто отбрасывается.

</details>

<details><summary>Решение</summary>

```python
import json
import socket
import struct
import threading


def send(sock, obj):
    body = json.dumps(obj).encode()
    sock.sendall(struct.pack("!I", len(body)) + body)


def recv_exact(sock, n):
    data = b""
    while len(data) < n:
        chunk = sock.recv(n - len(data))
        if not chunk:
            raise ConnectionError("closed")
        data += chunk
    return data


def recv(sock):
    (n,) = struct.unpack("!I", recv_exact(sock, 4))
    return json.loads(recv_exact(sock, n))


class Client:
    def __init__(self, sock):
        self.sock, self.next_id, self.pending = sock, 1, {}
        self.lock = threading.Lock()
        threading.Thread(target=self._read_loop, daemon=True).start()

    def _read_loop(self):
        try:
            while True:
                reply = recv(self.sock)
                with self.lock:
                    slot = self.pending.pop(reply["id"], None)   # late replies for gone calls are dropped
                if slot:
                    slot[1].update(reply)
                    slot[0].set()
        except (ConnectionError, OSError):
            pass

    def call(self, method, params, timeout):
        with self.lock:
            call_id, self.next_id = self.next_id, self.next_id + 1
            event, result = threading.Event(), {}
            self.pending[call_id] = (event, result)
        send(self.sock, {"id": call_id, "method": method, "params": params})
        if not event.wait(timeout):
            with self.lock:
                self.pending.pop(call_id, None)               # forget the call, do not leak it
            raise TimeoutError(f"{method} timed out")
        return result["result"]


def server(conn):
    import time
    def handle(req):
        time.sleep(req["params"]["delay"])
        send(conn, {"id": req["id"], "result": req["method"].upper()})
    while True:
        threading.Thread(target=handle, args=(recv(conn),)).start()


a, b = socket.socketpair()
threading.Thread(target=server, args=(b,), daemon=True).start()
client = Client(a)
print(client.call("fast", {"delay": 0}, timeout=1))
try:
    client.call("slow", {"delay": 0.5}, timeout=0.1)
except TimeoutError as exc:
    print(exc, "| pending:", len(client.pending))
```

```text
FAST
slow timed out | pending: 0
```

</details>

---
title: "Обмен в реальном времени и RPC: основы"
lang: ru
track: networks
kind: module
doc: basics
slug: 09-realtime-and-rpc
part: 1
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Обмен в реальном времени и RPC: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [HTTP](../05-http/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

В модели «запрос — ответ» ([HTTP](../05-http/basics.ru.md)) клиент сам спрашивает сервер. Если нужно мгновенно показать новое сообщение или цену, приходится выбирать способ доставки «от сервера к клиенту».

## Способы «сервер пишет первым»

| Способ | Как работает | Направление | Особенности |
|---|---|---|---|
| Опрос (polling) | клиент спрашивает каждые N секунд | клиент → сервер | просто, но задержка до N секунд и много пустых запросов |
| Длинный опрос (long polling) | сервер держит запрос открытым, пока не появятся данные | клиент → сервер | меньше пустых ответов, но на каждое событие новый запрос |
| SSE | один HTTP-ответ-поток `text/event-stream` | сервер → клиент | текст, автопереподключение, работает через обычный HTTP |
| WebSocket | соединение «повышается» из HTTP в двунаправленный канал | в обе стороны | текст и бинарные данные, свой протокол кадров |

## WebSocket: рукопожатие

Соединение начинается как обычный HTTP/1.1 `GET` с заголовками `Upgrade: websocket` и `Sec-WebSocket-Key` (случайное значение). Сервер отвечает `101 Switching Protocols` и заголовком `Sec-WebSocket-Accept`: это SHA-1 от ключа клиента, склеенного с постоянной строкой из стандарта, в кодировке base64. Так клиент убеждается, что ответил именно сервер WebSocket, а не случайный HTTP-кэш:

```python
import base64
import hashlib

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


# the example key from RFC 6455, section 1.3
key = "dGhlIHNhbXBsZSBub25jZQ=="
print(accept_key(key))
print(accept_key(key) == "s3pPLMBiTxaQ9kYGzzhZRbK+xOo=")
```

```text
s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
True
```

Значение совпало с примером из [RFC 6455](https://www.rfc-editor.org/rfc/rfc6455). После ответа 101 по тому же [TCP](../03-tcp-and-udp/overview.ru.md)-соединению идут уже не HTTP-сообщения, а кадры WebSocket.

## WebSocket: кадры

Каждый кадр начинается с заголовка: бит FIN (последний ли это кадр сообщения), код операции (`1` — текст, `2` — бинарные данные, `8` — закрытие, `9` — ping, `10` — pong), бит маски и длина. Длина кодируется переменно: до 125 байт — в одном байте, до 65 535 — через 2 байта, больше — через 8 байт. Клиент **обязан** маскировать свои кадры 4-байтовым ключом (XOR); сервер свои кадры не маскирует:

```python
import struct

TEXT, BINARY, CLOSE, PING, PONG = 0x1, 0x2, 0x8, 0x9, 0xA


def encode_frame(opcode, payload, mask_key=None, fin=True):
    head = bytearray([(0x80 if fin else 0) | opcode])
    mask_bit = 0x80 if mask_key else 0
    n = len(payload)
    if n < 126:
        head.append(mask_bit | n)
    elif n < 65536:
        head.append(mask_bit | 126)
        head += struct.pack("!H", n)
    else:
        head.append(mask_bit | 127)
        head += struct.pack("!Q", n)
    if mask_key:
        head += mask_key
        payload = bytes(b ^ mask_key[i % 4] for i, b in enumerate(payload))
    return bytes(head) + payload


def decode_frame(data):
    """Return (fin, opcode, payload, rest)."""
    fin, opcode = bool(data[0] & 0x80), data[0] & 0x0F
    masked, n, pos = bool(data[1] & 0x80), data[1] & 0x7F, 2
    if n == 126:
        (n,) = struct.unpack("!H", data[2:4])
        pos = 4
    elif n == 127:
        (n,) = struct.unpack("!Q", data[2:10])
        pos = 10
    key = None
    if masked:
        key, pos = data[pos:pos + 4], pos + 4
    payload = data[pos:pos + n]
    if key:
        payload = bytes(b ^ key[i % 4] for i, b in enumerate(payload))
    return fin, opcode, payload, data[pos + n:]


# RFC 6455, section 5.7: a masked "Hello" and an unmasked one
masked = encode_frame(TEXT, b"Hello", mask_key=bytes([0x37, 0xFA, 0x21, 0x3D]))
print(masked.hex())
print(encode_frame(TEXT, b"Hello").hex())
print(decode_frame(masked))

# header size grows with the payload length: 2, 4 and 10 bytes
for size in (125, 126, 65535, 65536):
    print(size, len(encode_frame(BINARY, bytes(size))) - size)
```

```text
818537fa213d7f9f4d5158
810548656c6c6f
(True, 1, b'Hello', b'')
125 2
126 4
65535 4
65536 10
```

Первые две строки — примеры из стандарта: маскированный `Hello` занимает 11 байт, немаскированный — 7. Заголовок занимает 2, 4 или 10 байт в зависимости от длины данных.

## WebSocket на практике

Минимальный сервер: принять соединение, прочитать HTTP-запрос, ответить `101`, затем читать кадры. Ниже — всё вручную на сокетах (в реальных проектах пользуются готовыми библиотеками; здесь важно увидеть, что происходит «внутри»):

```python
import socket
import threading


def read_headers(conn):
    data = b""
    while b"\r\n\r\n" not in data:
        data += conn.recv(1024)
    return data.decode("ascii")


def recv_exact(conn, n):
    data = b""
    while len(data) < n:
        chunk = conn.recv(n - len(data))
        if not chunk:
            raise ConnectionError("closed")
        data += chunk
    return data


def read_frame(conn):
    head = recv_exact(conn, 2)
    n = head[1] & 0x7F
    ext = recv_exact(conn, {126: 2, 127: 8}.get(n, 0))   # extended length, if any
    if n == 126:
        (n,) = struct.unpack("!H", ext)
    elif n == 127:
        (n,) = struct.unpack("!Q", ext)
    mask = recv_exact(conn, 4 if head[1] & 0x80 else 0)
    return decode_frame(head + ext + mask + recv_exact(conn, n))


def serve(listener):
    conn, _ = listener.accept()
    with conn:
        request = read_headers(conn)
        key = [l.split(": ")[1] for l in request.split("\r\n")
               if l.lower().startswith("sec-websocket-key")][0]
        conn.sendall(("HTTP/1.1 101 Switching Protocols\r\n"
                      "Upgrade: websocket\r\nConnection: Upgrade\r\n"
                      f"Sec-WebSocket-Accept: {accept_key(key)}\r\n\r\n").encode())
        while True:
            fin, opcode, payload, _ = read_frame(conn)
            if opcode == CLOSE:
                conn.sendall(encode_frame(CLOSE, payload))   # echo the close code
                return
            conn.sendall(encode_frame(TEXT, payload.upper()))  # server frames are not masked


listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
threading.Thread(target=serve, args=(listener,), daemon=True).start()

client = socket.create_connection(listener.getsockname())
client.sendall(b"GET /chat HTTP/1.1\r\nHost: localhost\r\nUpgrade: websocket\r\n"
               b"Connection: Upgrade\r\nSec-WebSocket-Key: dGhlIHNhbXBsZSBub25jZQ==\r\n"
               b"Sec-WebSocket-Version: 13\r\n\r\n")
reply = client.recv(4096).decode()
print(reply.splitlines()[0])
print([l for l in reply.splitlines() if l.startswith("Sec-WebSocket-Accept")][0])

key = b"\x01\x02\x03\x04"                               # clients must mask every frame
client.sendall(encode_frame(TEXT, b"hello", mask_key=key))
print(decode_frame(client.recv(1024))[:3])
client.sendall(encode_frame(CLOSE, struct.pack("!H", 1000), mask_key=key))   # 1000 = normal closure
fin, opcode, payload, _ = decode_frame(client.recv(1024))
print(opcode == CLOSE, struct.unpack("!H", payload)[0])
client.close()
```

```text
HTTP/1.1 101 Switching Protocols
Sec-WebSocket-Accept: s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
(True, 1, b'HELLO')
True 1000
```

Клиент отправил текст `hello`, сервер ответил кадром `HELLO` и на кадр закрытия с кодом `1000` (нормальное завершение) ответил таким же кадром.

## SSE: поток событий

Сервер отвечает `Content-Type: text/event-stream` и не закрывает ответ, а дописывает события. Событие — строки `поле: значение`, завершённые **пустой строкой**. Поля: `data` (несколько строк склеиваются через перевод строки), `event` (имя типа), `id` (последний идентификатор), `retry` (пауза до переподключения); строка с `:` в начале — комментарий (часто используют как keep-alive). Разбор потока:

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


body = (": keep-alive\n"
        "id: 1\ndata: first\n\n"
        "event: price\ndata: {\"btc\":\n"
        "data: 100}\n\n"
        "retry: 3000\n"
        "data: unfinished")
for ev in parse_sse(body):
    print(ev)
```

```text
{'event': 'message', 'data': 'first', 'id': '1'}
{'event': 'price', 'data': '{"btc":\n100}', 'id': '1'}
```

Теперь настоящий сервер на `http.server` и клиент: после обрыва браузер сам переподключается и отправляет заголовок `Last-Event-ID`, чтобы сервер продолжил с нужного места:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        last = self.headers.get("Last-Event-ID", "0")      # sent by the browser on reconnect
        self.send_response(200)
        self.send_header("Content-Type", "text/event-stream")
        self.send_header("Cache-Control", "no-cache")
        self.end_headers()
        for i in range(int(last) + 1, int(last) + 4):
            self.wfile.write(f"id: {i}\ndata: tick {i}\n\n".encode())
            self.wfile.flush()                             # push each event immediately

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
port = server.server_address[1]


def fetch(headers=None):
    conn = http.client.HTTPConnection("127.0.0.1", port)
    conn.request("GET", "/events", headers=headers or {})
    resp = conn.getresponse()
    body = resp.read().decode()           # the handler closes the stream after 3 events
    conn.close()
    return resp.getheader("Content-Type"), list(parse_sse(body))


ctype, events = fetch()
print(ctype, [e["data"] for e in events])
ctype, events = fetch({"Last-Event-ID": "3"})     # resume after the last seen event
print([e["data"] for e in events])
server.shutdown()
```

```text
text/event-stream ['tick 1', 'tick 2', 'tick 3']
['tick 4', 'tick 5', 'tick 6']
```

## Ошибки новичков

- ❌ Считать WebSocket заменой HTTP для всего → ✅ для обычных запросов HTTP проще, кэшируется и масштабируется.
- ❌ Забыть пустую строку после события SSE → ✅ без неё событие не будет доставлено (последнее событие в примере выше осталось недописанным).
- ❌ Отправлять с клиента немаскированные кадры → ✅ сервер обязан закрыть такое соединение.
- ❌ Не отвечать на ping → ✅ соединение сочтут мёртвым.
- ❌ Полагаться на то, что соединение живёт вечно → ✅ нужны переподключение и повторная синхронизация состояния.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../05-http/overview.ru.md), [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md)

## Источники

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [WHATWG HTML: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [MDN: WebSocket API](https://developer.mozilla.org/en-US/docs/Web/API/WebSockets_API)

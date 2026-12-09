---
title: "Обмен в реальном времени и RPC: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 09-realtime-and-rpc
part: 2
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Обмен в реальном времени и RPC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры этого файла используют функции кадров из [основ](basics.ru.md): рукопожатие и кодирование и разбор кадров (тот же код, собранный в одном блоке).

```python
import base64
import hashlib
import struct

TEXT, BINARY, CLOSE, PING, PONG = 0x1, 0x2, 0x8, 0x9, 0xA

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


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


```

## Фрагментация и управляющие кадры WebSocket

Большое сообщение можно разбить на несколько кадров: первый несёт тип (текст или бинарный) и `FIN=0`, остальные имеют код `0` (продолжение), последний — `FIN=1`. Между фрагментами разрешены **управляющие** кадры (ping, pong, close): они не фрагментируются и не должны ждать окончания сообщения. На ping получатель обязан ответить pong с теми же данными — так проверяют, что соединение живо:

```python
# a message split into fragments: first frame has opcode TEXT and FIN=0,
# the rest use opcode 0 (continuation); control frames may be interleaved
stream = (encode_frame(TEXT, b"Hel", fin=False)
          + encode_frame(PING, b"are you there?")
          + encode_frame(0x0, b"lo ", fin=False)
          + encode_frame(0x0, b"world", fin=True))

message, opcode, rest = b"", None, stream
while rest:
    fin, op, payload, rest = decode_frame(rest)
    if op == PING:
        print("ping ->", payload, "-> answer with a pong carrying the same payload")
        continue
    if op != 0x0:
        opcode = op
    message += payload
    if fin:
        print("message:", message, "type:", "text" if opcode == TEXT else "binary")
```

```text
ping -> b'are you there?' -> answer with a pong carrying the same payload
message: b'Hello world' type: text
```

Код `0x0` в потоке — продолжение; сообщение собрано, только когда пришёл кадр с `FIN=1`.

## Закрытие и коды

Закрытие — тоже кадр (код операции `8`): первые два байта данных — код причины, дальше необязательный текст. Одна сторона отправляет close, вторая отвечает таким же кадром, и только после этого закрывается TCP-соединение. Частые коды: `1000` — нормальное завершение, `1001` — «ухожу» (страница закрыта, сервер перезапускается), `1002` — нарушение протокола, `1007` — данные не соответствуют типу (например, невалидный UTF-8 в текстовом кадре), `1008` — нарушена политика, `1009` — сообщение слишком большое, `1011` — внутренняя ошибка сервера.

## Живость соединения и переподключение

[TCP](../03-tcp-and-udp/overview.ru.md) сам не замечает, что собеседник пропал без закрытия ([программирование сокетов](../08-sockets/expert.ru.md)), а прокси и балансировщики закрывают «молчащие» соединения. Поэтому:

- прикладной **heartbeat**: ping раз в 20–30 секунд и таймаут ожидания pong; для SSE — комментарий `: keep-alive`;
- **переподключение с нарастающей паузой и случайным разбросом** (exponential backoff с jitter), чтобы после сбоя тысячи клиентов не подключились одновременно;
- после переподключения **восстановить состояние**: SSE умеет это встроенно (`Last-Event-ID`, см. [основы](basics.ru.md)), у WebSocket такого механизма нет, и порядковые номера сообщений нужно вводить самому;
- сервер должен ограничивать размер сообщения и очередь отправки медленному клиенту, иначе один «тормозной» клиент съест память (противодавление, backpressure).

## Масштабирование

Соединение живёт на конкретном сервере, поэтому «разослать всем» требует общей шины: Redis pub/sub, брокер сообщений или специализированный шлюз. Балансировщик должен уметь долгоживущие соединения и не обрывать их при каждом обновлении. Подробнее — в модуле про балансировку (в дорожной карте [трека](../../overview.ru.md)).

## RPC: идея и подводные камни

**RPC** (remote procedure call) делает вызов функции на другой машине похожим на локальный. Но у сетевого вызова есть то, чего нет у локального: он может не дойти, дойти дважды, выполниться и потерять ответ, идти долго. Поэтому у хорошего RPC есть: **дедлайны** (сколько ждать), **коды ошибок**, **идемпотентность** для безопасных повторов и **соответствие ответа запросу** по идентификатору.

### Protocol Buffers: компактный бинарный формат

В Protocol Buffers сообщение — набор пар «тег — значение». Тег = `(номер_поля << 3) | тип_передачи`. Целые числа кодируются **varint**: 7 бит данных в байте, старший бит означает «дальше будут ещё байты». Строки и вложенные сообщения идут как «длина + байты». Так кодируется `{id = 150, name = "testing"}`, а затем сообщение упаковывается в кадр gRPC: 1 байт «сжато ли» и 4 байта длины перед данными (это тот же префикс длины, что и в [кадрировании](../08-sockets/advanced.ru.md)):

```python
import struct


def varint(n):
    """Protobuf base-128 varint: 7 bits per byte, high bit = more bytes follow."""
    out = bytearray()
    while True:
        byte = n & 0x7F
        n >>= 7
        out.append(byte | (0x80 if n else 0))
        if not n:
            return bytes(out)


def read_varint(data):
    n = shift = 0
    for i, byte in enumerate(data):
        n |= (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return n, data[i + 1:]
    raise ValueError("truncated varint")


# the example from the protobuf documentation: field 1 = 150 is 08 96 01
print(varint(150).hex(), varint(1).hex(), varint(300).hex())
print(read_varint(varint(300)))

# message { int32 id = 1; string name = 2; }: tag = (field_number << 3) | wire_type
msg = bytes([1 << 3 | 0]) + varint(150) + bytes([2 << 3 | 2]) + varint(7) + b"testing"
print(msg.hex())

# gRPC message framing: 1 byte compressed flag + 4 byte big-endian length + payload
frame = struct.pack("!BI", 0, len(msg)) + msg
print(frame[:5].hex(), len(frame))
```

```text
9601 01 ac02
(300, b'')
089601120774657374696e67
000000000c 17
```

`08 96 01` — классический пример из документации Protocol Buffers: поле 1 со значением 150. Кадр содержит 17 байт: 5 байт заголовка и 12 байт данных.

### Мультиплексирование вызовов

Одно соединение может нести много одновременных вызовов, если у каждого есть `id`. Ответы приходят в любом порядке, и именно `id` связывает их с запросами; медленный вызов не задерживает быстрый:

```python
import json
import socket
import struct
import threading
import time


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


def serve(conn):
    """Handle every request in its own thread: a slow call must not block the fast one."""
    lock = threading.Lock()

    def handle(req):
        time.sleep(req["params"]["delay"])
        with lock:
            send(conn, {"id": req["id"], "result": req["params"]["delay"] * 10})

    try:
        while True:
            threading.Thread(target=handle, args=(recv(conn),)).start()
    except ConnectionError:
        pass


a, b = socket.socketpair()
threading.Thread(target=serve, args=(b,), daemon=True).start()

send(a, {"id": 1, "method": "slow", "params": {"delay": 0.3}})
send(a, {"id": 2, "method": "fast", "params": {"delay": 0.0}})
print([recv(a)["id"] for _ in range(2)])      # responses come back out of order; "id" matches them
a.close()
```

```text
[2, 1]
```

Быстрый вызов (`id` 2) вернулся раньше медленного (`id` 1). В gRPC роль `id` играют потоки [HTTP/2](../07-http2-http3/overview.ru.md): каждый вызов идёт в своём потоке, а блокировка очереди на уровне HTTP не возникает (на уровне TCP — возникает, см. модуль про HTTP/3).

### gRPC: что добавляет поверх

gRPC — это RPC поверх HTTP/2: контракт описывается в `.proto`-файле, из него генерируется код клиента и сервера, сообщения кодируются Protocol Buffers. Есть четыре вида вызовов: обычный (один запрос — один ответ), потоковый от сервера, потоковый от клиента и двунаправленный. У каждого вызова есть **дедлайн** (передаётся серверу и учитывается при вложенных вызовах), метаданные (заголовки) и **код статуса** (`OK`, `DEADLINE_EXCEEDED`, `UNAVAILABLE`, `NOT_FOUND` и другие).

## Лучшие практики

- Для «сервер сообщает клиенту» без обратных сообщений берите SSE: проще WebSocket и сам переподключается.
- Для WebSocket закладывайте heartbeat, лимиты размера, переподключение и версию протокола сообщений.
- Каждому RPC-вызову задавайте дедлайн; повторять автоматически можно только идемпотентные вызовы.
- Не меняйте номера полей Protocol Buffers у существующих полей: старые клиенты сломаются; новые поля добавляйте с новыми номерами.
- Не храните состояние только в соединении: оно исчезнет при переподключении.

## Частые ошибки

- ❌ Нет таймаута на вызов → ✅ дедлайн на каждый вызов, иначе зависший сервер подвесит клиента.
- ❌ Автоматические повторы для неидемпотентных операций → ✅ ключ идемпотентности или повторять только чтения.
- ❌ Читать данные WebSocket как «одно сообщение — одно чтение» → ✅ собирать фрагменты по `FIN`.
- ❌ Рассылать всем клиентам из одного процесса при нескольких экземплярах сервера → ✅ общая шина сообщений.

## Сравнение с другими технологиями

- В [Python](../../../python/overview.ru.md) готовые серверы WebSocket и gRPC строятся на `asyncio`; кадры и сокеты скрыты в библиотеках.
- REST поверх HTTP проще, лучше кэшируется и понятен любому клиенту; gRPC компактнее, быстрее и строже по контракту, но хуже подходит для публичного API в браузере.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md)

## Источники

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)

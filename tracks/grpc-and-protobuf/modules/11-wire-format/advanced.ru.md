---
title: "Формат на проводе: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Формат на проводе: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Кадры HTTP/2

Между клиентом и сервером стоит маленький TCP-прокси, который пересылает байты и читает заголовки кадров.

`frames.py`:

```python
import socket
import threading
from concurrent import futures

import grpc

import wire_pb2
import wire_pb2_grpc

TYPES = {0: "DATA", 1: "HEADERS"}          # other frame types are skipped


class Echo(wire_pb2_grpc.EchoServicer):
    def Say(self, request, context):
        return wire_pb2.Text(value=request.value.upper())


def pump(source, target, label, skip_preface):
    buffer = b""
    try:
        while chunk := source.recv(65536):
            target.sendall(chunk)                        # forward unchanged, then inspect
            buffer += chunk
            if skip_preface and len(buffer) >= 24:
                buffer, skip_preface = buffer[24:], False  # "PRI * HTTP/2.0..."
            while not skip_preface and len(buffer) >= 9:
                length = int.from_bytes(buffer[:3], "big")
                if len(buffer) < 9 + length:
                    break
                kind, stream = buffer[3], int.from_bytes(buffer[5:9], "big")
                if kind in TYPES and stream:
                    detail = f" {buffer[9:9 + length].hex(' ')}" if kind == 0 else ""
                    log.append(f"{label} {TYPES[kind]:7} stream={stream}{detail}")
                buffer = buffer[9 + length:]
    except OSError:
        pass                                         # the call is over, the sockets closed


log = []
server = grpc.server(futures.ThreadPoolExecutor(max_workers=2))
wire_pb2_grpc.add_EchoServicer_to_server(Echo(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()

listener = socket.create_server(("127.0.0.1", 0))        # a tiny TCP proxy between them


def proxy():
    client, _ = listener.accept()
    upstream = socket.create_connection(("127.0.0.1", port))
    threading.Thread(target=pump, args=(client, upstream, "->", True), daemon=True).start()
    pump(upstream, client, "<-", False)


threading.Thread(target=proxy, daemon=True).start()
with grpc.insecure_channel(f"127.0.0.1:{listener.getsockname()[1]}") as channel:
    print(wire_pb2_grpc.EchoStub(channel).Say(wire_pb2.Text(value="hi"), timeout=5).value)
    print("\n".join(log))
server.stop(None)
```

```text
HI
-> HEADERS stream=1
-> DATA    stream=1 00 00 00 00 04 0a 02 68 69
<- HEADERS stream=1
<- DATA    stream=1 00 00 00 00 04 0a 02 48 49
<- HEADERS stream=1
```

Видна вся структура вызова:

1. `HEADERS` от клиента: метод, путь, метаданные, `grpc-timeout`.
2. `DATA`: префикс `00` (не сжато) `00 00 00 04` (длина) и сообщение `0a 02 68 69`.
3. `HEADERS` сервера, `DATA` с ответом и завершающий `HEADERS` — это trailers с `grpc-status`.

Все кадры вызова несут один номер потока.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113.html)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541.html)

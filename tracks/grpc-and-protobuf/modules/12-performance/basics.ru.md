---
title: "Производительность: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Стриминг](../04-streaming/overview.ru.md), [Формат на проводе](../11-wire-format/overview.ru.md) · **Время:** ~2 ч

Модуль о лимитах, сжатии и соединениях. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Лимит размера сообщения

`blob.proto`:

```protobuf
syntax = "proto3";
package blob.v1;

message Request { int32 size = 1; }
message Blob { bytes data = 1; }

service Blobs {
  rpc Get(Request) returns (Blob);
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. blob.proto
```

`limits.py`:

```python
from concurrent import futures

import grpc

import blob_pb2
import blob_pb2_grpc


class Blobs(blob_pb2_grpc.BlobsServicer):
    def Get(self, request, context):
        return blob_pb2.Blob(data=b"x" * request.size)


server = grpc.server(futures.ThreadPoolExecutor(max_workers=2))
blob_pb2_grpc.add_BlobsServicer_to_server(Blobs(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()


def get(size, options=()):
    with grpc.insecure_channel(f"127.0.0.1:{port}", options=options) as channel:
        try:
            reply = blob_pb2_grpc.BlobsStub(channel).Get(blob_pb2.Request(size=size), timeout=10)
            print(size, "->", len(reply.data), "bytes")
        except grpc.RpcError as error:
            print(size, "->", error.code().name, "-", error.details().split(":")[-1].strip())


get(1_000_000)
get(5_000_000)
get(5_000_000, [("grpc.max_receive_message_length", 8 * 1024 * 1024)])
server.stop(None)
```

```text
1000000 -> 1000000 bytes
5000000 -> RESOURCE_EXHAUSTED - Received message larger than max (5000005 vs. 4194304))
5000000 -> 5000000 bytes
```

Клиент отклонил ответ больше 4 194 304 байт, пока лимит не подняли. Поднимать его — крайняя мера: большие данные лучше делить на части потоком.

## Что запомнить

- Канал один
- 4 МБ по умолчанию
- Большое — потоком
- Сжатие не бесплатно
- Сначала измерьте

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Performance best practices with gRPC (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC: Performance best practices](https://grpc.io/docs/guides/performance/)
- [gRPC: Compression](https://grpc.io/docs/guides/compression/)
- [Reliable gRPC services with deadlines and message limits (.NET configuration)](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)

---
title: "Производительность"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 12-performance
part: 3
levels: [1, 2, 3, 4]
tags: [grpc, performance, compression, message-size, connection-pooling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Производительность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Главное: **переиспользовать каналы**, не слать огромные сообщения (по умолчанию приём ограничен 4 МБ), делить большие данные на поток и включать **сжатие** только там, где оно окупается.

## Ключевые идеи

- Канал один
- 4 МБ по умолчанию
- Большое — потоком
- Сжатие не бесплатно
- Сначала измерьте

## Минимальный пример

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

## Когда это нужно

- **Нужно:** высокая нагрузка и крупные данные.
- **Не нужно:** оптимизировать без измерений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | лимит размера |
| [2. Продвинутая](advanced.ru.md) | сжатие и каналы |
| [3. Экспертная](expert.ru.md) | где тратится время, как мерить |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: тестирование и инструменты](../13-testing-and-tooling/overview.ru.md)
- [Балансировка](../10-load-balancing-and-proxies/overview.ru.md)
- [Наблюдаемость: метрики](../../../observability/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

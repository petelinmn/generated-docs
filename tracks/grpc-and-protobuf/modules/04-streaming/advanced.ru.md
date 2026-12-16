---
title: "Стриминг: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Стриминг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## То же на Python

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. streams.proto
```

`streams.py`:

```python
from concurrent import futures

import grpc

import streams_pb2 as pb
import streams_pb2_grpc as rpc


class Streams(rpc.StreamsServicer):
    def Countdown(self, request, context):
        for i in range(request.value, 0, -1):
            yield pb.Number(value=i)

    def Sum(self, request_iterator, context):
        return pb.Number(value=sum(n.value for n in request_iterator))

    def RunningTotal(self, request_iterator, context):
        total = 0
        for n in request_iterator:
            total += n.value
            yield pb.Number(value=total)


server = grpc.server(futures.ThreadPoolExecutor(max_workers=4))
rpc.add_StreamsServicer_to_server(Streams(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()

with grpc.insecure_channel(f"127.0.0.1:{port}") as channel:
    stub = rpc.StreamsStub(channel)
    print([n.value for n in stub.Countdown(pb.Number(value=3))])
    print(stub.Sum(iter([pb.Number(value=v) for v in (1, 2, 3, 4)])).value)
    print([n.value for n in stub.RunningTotal(iter([pb.Number(value=v) for v in (5, 10, 20)]))])

server.stop(None)
```

```text
[3, 2, 1]
10
[5, 15, 35]
```

Серверный поток — генератор, клиентский — итератор.

## Завершение и отмена

- Клиент обязан вызвать `CompleteAsync`, иначе сервер ждёт новых сообщений.
- Долгий поток проверяет `context.CancellationToken`: клиент мог уйти.
- Ошибка завершает весь вызов; отправить «ошибку одного элемента» статусом нельзя — для этого поле в сообщении.

## Параллельность

В .NET на одном потоке одновременно допустима только одна операция записи. Если пишут несколько задач, сведите их в одну очередь, например `System.Threading.Channels`. Читать и писать одновременно в двунаправленном вызове можно: это независимые направления.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Core concepts, RPC life cycle](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC services with C#: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC performance best practices: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)

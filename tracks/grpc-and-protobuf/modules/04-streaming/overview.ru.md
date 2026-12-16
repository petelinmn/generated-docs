---
title: "Стриминг"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 04-streaming
part: 1
levels: [1, 2, 3, 4]
tags: [grpc, streaming, async-streams, backpressure, cancellation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Стриминг

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кроме обычного «запрос — ответ» gRPC даёт **серверный**, **клиентский** и **двунаправленный** поток сообщений внутри одного вызова. Порядок сообщений в каждом направлении сохраняется.

## Ключевые идеи

- `stream` делает направление потоковым
- Порядок сохраняется
- Клиент закрывает свою сторону
- Одна запись за раз
- Deadline — на весь поток

## Минимальный пример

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

## Когда это нужно

- **Нужно:** ленты событий, загрузка частями, интерактивный обмен.
- **Не нужно:** обычный CRUD.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | контракт и три вида вызовов |
| [2. Продвинутая](advanced.ru.md) | Python, отмена, параллельность |
| [3. Экспертная](expert.ru.md) | flow control, время жизни, выбор |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: ошибки и дедлайны](../05-errors-and-deadlines/overview.ru.md)
- [Производительность](../12-performance/overview.ru.md)
- [C#: асинхронные потоки](../../../csharp/overview.ru.md)
- [RxJS](../../../rxjs/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

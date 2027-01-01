---
title: "Первый сервис"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 03-first-service
part: 1
levels: [1, 2, 3, 4]
tags: [grpc, unary, csharp, python, code-generation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Первый сервис

🌐 **Русский** · [English](overview.en.md)

## Коротко

Один файл `.proto` даёт серверную заготовку и клиентов на разных языках. Здесь — унарный вызов: сервер на ASP.NET Core, клиенты на C# и Python.

## Ключевые идеи

- Один `.proto` — все языки
- Генерация при сборке
- Сервис наследует `XBase`
- Канал переиспользуется
- Каждому вызову — deadline

## Минимальный пример

```python
from concurrent import futures

import grpc

import greet_pb2
import greet_pb2_grpc


class Greeter(greet_pb2_grpc.GreeterServicer):
    def SayHello(self, request, context):
        return greet_pb2.HelloReply(message=f"Hello, {request.name}")


server = grpc.server(futures.ThreadPoolExecutor(max_workers=4))
greet_pb2_grpc.add_GreeterServicer_to_server(Greeter(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()

with grpc.insecure_channel(f"127.0.0.1:{port}") as channel:
    stub = greet_pb2_grpc.GreeterStub(channel)
    print(stub.SayHello(greet_pb2.HelloRequest(name="Bob"), timeout=5).message)

server.stop(None)
```

```text
Hello, Bob
```

## Когда это нужно

- **Нужно:** первый сервис и проверка совместимости языков.
- **Дальше:** ошибки, deadline, TLS — без них не выпускайте.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | контракт, проект, сервер и два клиента |
| [2. Продвинутая](advanced.ru.md) | Python-сервер, жизненный цикл, без TLS |
| [3. Экспертная](expert.ru.md) | сгенерированный код, виды вызовов, потоки |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: стриминг](../04-streaming/overview.ru.md)
- [Ошибки и дедлайны](../05-errors-and-deadlines/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [C#](../../../csharp/overview.ru.md)
- [Python](../../../python/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [02 · gRPC (Go microservices)](../../../go-microservices/modules/02-grpc/overview.ru.md)

---
title: "Первый сервис: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Первый сервис: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Всё на Python

Генерация кода:

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. greet.proto
```

Появляются `greet_pb2.py` (сообщения) и `greet_pb2_grpc.py` (stub и servicer).

`server_and_client.py`:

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

## Жизненный цикл в .NET

- Сервис создаётся на каждый вызов; зависимости приходят через конструктор из DI.
- Канал дорогой и потокобезопасный: его переиспользуют. Stub лёгкий.
- В приложении клиент регистрируют через `builder.Services.AddGrpcClient<Greeter.GreeterClient>(o => o.Address = new Uri(url))` из пакета `Grpc.Net.ClientFactory`.

## Без TLS

Пример слушает HTTP/2 без шифрования (`HttpProtocols.Http2`), это годится только для локальной разработки. В продакшене — [TLS](../08-security/basics.ru.md).

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Tutorial: Create a gRPC client and server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/grpc/grpc-start)
- [gRPC services with C#](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/en-us/aspnet/core/grpc/client)

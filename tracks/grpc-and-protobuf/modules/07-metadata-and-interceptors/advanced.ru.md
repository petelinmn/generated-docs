---
title: "Метаданные и перехватчики: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Метаданные и перехватчики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## То же на Python

`interceptor.py`:

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. greet.proto
```

```python
from concurrent import futures

import grpc

import greet_pb2
import greet_pb2_grpc


class Logging(grpc.ServerInterceptor):
    def intercept_service(self, continuation, handler_call_details):
        metadata = dict(handler_call_details.invocation_metadata)
        print("server:", handler_call_details.method, "tenant =", metadata.get("x-tenant"))
        return continuation(handler_call_details)


class Greeter(greet_pb2_grpc.GreeterServicer):
    def SayHello(self, request, context):
        context.set_trailing_metadata((("x-rows", "1"),))
        return greet_pb2.HelloReply(message=f"Hello, {request.name}")


server = grpc.server(futures.ThreadPoolExecutor(max_workers=2), interceptors=[Logging()])
greet_pb2_grpc.add_GreeterServicer_to_server(Greeter(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()

with grpc.insecure_channel(f"127.0.0.1:{port}") as channel:
    stub = greet_pb2_grpc.GreeterStub(channel)
    reply, call = stub.SayHello.with_call(greet_pb2.HelloRequest(name="Bob"),
                                          metadata=(("x-tenant", "acme"),), timeout=5)
    print(reply.message, dict(call.trailing_metadata()))

server.stop(None)
```

```text
server: /greet.v1.Greeter/SayHello tenant = acme
Hello, Bob {'x-rows': '1'}
```

`with_call` возвращает не только ответ, но и объект вызова с метаданными.

## Правила имён

- ключи приводятся к нижнему регистру;
- префикс `grpc-` зарезервирован;
- бинарные значения — ключ с суффиксом `-bin`;
- размер заголовков ограничен: большие данные — в сообщения.

## Порядок перехватчиков

В .NET серверные перехватчики выполняются в порядке регистрации: первый — внешний. Глобальные (из `AddGrpc`) выполняются раньше добавленных для конкретного сервиса.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Metadata](https://grpc.io/docs/guides/metadata/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [gRPC interceptors on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/interceptors)
- [gRPC Python API: interceptors](https://grpc.github.io/grpc/python/grpc.html)

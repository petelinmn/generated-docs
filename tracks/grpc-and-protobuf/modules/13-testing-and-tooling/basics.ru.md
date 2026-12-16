---
title: "Тестирование и инструменты: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, grpcurl 1.9.3, buf 1.76"
status: draft
updated: 2026-12-16
---

# Тестирование и инструменты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Эволюция схемы](../06-schema-evolution/overview.ru.md), [Ошибки и дедлайны](../05-errors-and-deadlines/overview.ru.md) · **Время:** ~2 ч

Модуль о тестах и инструментах вокруг `.proto`. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Тест через настоящий канал

`greet.proto`:

```protobuf
syntax = "proto3";

package greet.v1;
option csharp_namespace = "Greet";

service Greeter {
  rpc SayHello(HelloRequest) returns (HelloReply);
}

message HelloRequest {
  string name = 1;
}

message HelloReply {
  string message = 1;
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. greet.proto
```

`test_greeter.py`:

```python
from concurrent import futures

import grpc
import pytest

import greet_pb2
import greet_pb2_grpc


class Greeter(greet_pb2_grpc.GreeterServicer):
    def SayHello(self, request, context):
        if not request.name:
            context.abort(grpc.StatusCode.INVALID_ARGUMENT, "name is required")
        return greet_pb2.HelloReply(message=f"Hello, {request.name}")


@pytest.fixture
def stub():
    server = grpc.server(futures.ThreadPoolExecutor(max_workers=2))
    greet_pb2_grpc.add_GreeterServicer_to_server(Greeter(), server)
    port = server.add_insecure_port("127.0.0.1:0")          # a free port for every test
    server.start()
    with grpc.insecure_channel(f"127.0.0.1:{port}") as channel:
        yield greet_pb2_grpc.GreeterStub(channel)
    server.stop(None)


def test_greets(stub):
    assert stub.SayHello(greet_pb2.HelloRequest(name="Ann"), timeout=5).message == "Hello, Ann"


def test_rejects_empty_name(stub):
    with pytest.raises(grpc.RpcError) as error:
        stub.SayHello(greet_pb2.HelloRequest(), timeout=5)
    assert error.value.code() == grpc.StatusCode.INVALID_ARGUMENT
```

```text
..                                                                       [100%]
2 passed in 0.79s
```

Сервер на свободном порту поднимается в фикстуре: проверяются сериализация, статусы и транспорт, а не только код метода.

## Что запомнить

- Тестируйте настоящий вызов
- Reflection помогает отлаживать
- `buf` защищает контракт
- Свободные порты и timeout
- Проверки — в CI

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [grpcurl](https://github.com/fullstorydev/grpcurl)
- [gRPC: Reflection](https://grpc.io/docs/guides/reflection/)
- [Buf: lint](https://buf.build/docs/lint/overview/)
- [Buf: breaking change detection](https://buf.build/docs/breaking/overview/)
- [Test gRPC services in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/test-services)

---
title: "Тестирование и инструменты"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 13-testing-and-tooling
part: 3
levels: [1, 2, 3, 4]
tags: [grpc, testing, grpcurl, reflection, buf, lint]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, grpcurl 1.9.3, buf 1.76"
status: draft
updated: 2026-12-16
---

# Тестирование и инструменты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сервис тестируют настоящим вызовом по loopback; вручную его изучают через **reflection** и `grpcurl`; схему проверяет **buf**: стиль (`lint`) и совместимость (`breaking`).

## Ключевые идеи

- Тестируйте настоящий вызов
- Reflection помогает отлаживать
- `buf` защищает контракт
- Свободные порты и timeout
- Проверки — в CI

## Минимальный пример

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

## Когда это нужно

- **Всегда:** тесты сервиса и проверка схемы в CI.
- **Reflection:** разработка и внутренние среды.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | тест через канал |
| [2. Продвинутая](advanced.ru.md) | grpcurl и buf |
| [3. Экспертная](expert.ru.md) | уровни тестов, .NET, отладка |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: проектирование API](../14-api-design/overview.ru.md)
- [Тестирование: интеграционные и контрактные тесты](../../../testing/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

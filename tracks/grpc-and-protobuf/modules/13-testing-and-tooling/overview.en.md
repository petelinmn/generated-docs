---
title: "Testing and tooling"
lang: en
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

# Testing and tooling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A service is tested with a real call over loopback; by hand it is explored through **reflection** and `grpcurl`; the schema is checked by **buf**: style (`lint`) and compatibility (`breaking`).

## Key ideas

- Test the real call
- Reflection helps debugging
- `buf` protects the contract
- Free ports and timeouts
- Checks in CI

## Minimal example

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

## When you need this

- **Always:** service tests and schema checks in CI.
- **Reflection:** development and internal environments.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a test through a channel |
| [2. Advanced](advanced.en.md) | grpcurl and buf |
| [3. Expert](expert.en.md) | test levels, .NET, debugging |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: API design](../14-api-design/overview.en.md)
- [Testing: integration and contract tests](../../../testing/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Track glossary](../../glossary.en.md)

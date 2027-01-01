---
title: "The first service"
lang: en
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

# The first service

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

One `.proto` file gives a server base and clients in different languages. Here is a unary call: an ASP.NET Core server with C# and Python clients.

## Key ideas

- One `.proto`, all languages
- Generation at build time
- A service inherits `XBase`
- The channel is reused
- Every call gets a deadline

## Minimal example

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

## When you need this

- **Needed:** a first service and a check of language interoperability.
- **Next:** errors, deadlines, TLS; do not release without them.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the contract, the project, a server and two clients |
| [2. Advanced](advanced.en.md) | a Python server, lifetimes, without TLS |
| [3. Expert](expert.en.md) | generated code, kinds of calls, threads |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: streaming](../04-streaming/overview.en.md)
- [Errors and deadlines](../05-errors-and-deadlines/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [C#](../../../csharp/overview.en.md)
- [Python](../../../python/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [02 · gRPC (Go microservices)](../../../go-microservices/modules/02-grpc/overview.en.md)

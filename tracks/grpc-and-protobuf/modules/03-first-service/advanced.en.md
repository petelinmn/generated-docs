---
title: "The first service: advanced theory"
lang: en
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

# The first service: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## All in Python

Generating the code:

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. greet.proto
```

`greet_pb2.py` (messages) and `greet_pb2_grpc.py` (stub and servicer) appear.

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

## Lifetimes in .NET

- A service is created per call; dependencies come through the constructor from DI.
- A channel is expensive and thread-safe: reuse it. A stub is light.
- In an application a client is registered with `builder.Services.AddGrpcClient<Greeter.GreeterClient>(o => o.Address = new Uri(url))` from the `Grpc.Net.ClientFactory` package.

## Without TLS

The example listens to HTTP/2 without encryption (`HttpProtocols.Http2`), which suits local development only. In production use [TLS](../08-security/basics.en.md).

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Tutorial: Create a gRPC client and server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/grpc/grpc-start)
- [gRPC services with C#](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/en-us/aspnet/core/grpc/client)

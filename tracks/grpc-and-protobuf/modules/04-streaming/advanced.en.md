---
title: "Streaming: advanced theory"
lang: en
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

# Streaming: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The same in Python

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

A server stream is a generator, a client stream is an iterator.

## Completion and cancellation

- The client must call `CompleteAsync`, otherwise the server waits for new messages.
- A long stream checks `context.CancellationToken`: the client may have left.
- An error ends the whole call; an "error of one item" cannot be sent as a status, use a field in the message.

## Concurrency

In .NET only one write operation at a time is allowed on a stream. If several tasks write, merge them into one queue, for example `System.Threading.Channels`. Reading and writing at the same time in a bidirectional call is fine: the directions are independent.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Core concepts, RPC life cycle](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC services with C#: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC performance best practices: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)

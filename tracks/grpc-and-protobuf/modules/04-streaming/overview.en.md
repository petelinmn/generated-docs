---
title: "Streaming"
lang: en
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

# Streaming

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Besides the ordinary request-reply, gRPC gives a **server**, **client** and **bidirectional** stream of messages inside one call. The order of messages in each direction is kept.

## Key ideas

- `stream` makes a direction streaming
- Order is kept
- The client closes its side
- One write at a time
- A deadline covers the whole stream

## Minimal example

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

## When you need this

- **Needed:** event feeds, chunked uploads, interactive exchange.
- **Not needed:** ordinary CRUD.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the contract and three kinds of calls |
| [2. Advanced](advanced.en.md) | Python, cancellation, concurrency |
| [3. Expert](expert.en.md) | flow control, lifetime, the choice |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: errors and deadlines](../05-errors-and-deadlines/overview.en.md)
- [Performance](../12-performance/overview.en.md)
- [C#: asynchronous streams](../../../csharp/overview.en.md)
- [RxJS](../../../rxjs/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Track glossary](../../glossary.en.md)

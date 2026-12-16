---
title: "Performance"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 12-performance
part: 3
levels: [1, 2, 3, 4]
tags: [grpc, performance, compression, message-size, connection-pooling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The main things: **reuse channels**, do not send huge messages (receiving is limited to 4 MB by default), split big data into a stream and switch **compression** on only where it pays off.

## Key ideas

- One channel
- 4 MB by default
- Big things as a stream
- Compression is not free
- Measure first

## Minimal example

```python
from concurrent import futures

import grpc

import blob_pb2
import blob_pb2_grpc


class Blobs(blob_pb2_grpc.BlobsServicer):
    def Get(self, request, context):
        return blob_pb2.Blob(data=b"x" * request.size)


server = grpc.server(futures.ThreadPoolExecutor(max_workers=2))
blob_pb2_grpc.add_BlobsServicer_to_server(Blobs(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()


def get(size, options=()):
    with grpc.insecure_channel(f"127.0.0.1:{port}", options=options) as channel:
        try:
            reply = blob_pb2_grpc.BlobsStub(channel).Get(blob_pb2.Request(size=size), timeout=10)
            print(size, "->", len(reply.data), "bytes")
        except grpc.RpcError as error:
            print(size, "->", error.code().name, "-", error.details().split(":")[-1].strip())


get(1_000_000)
get(5_000_000)
get(5_000_000, [("grpc.max_receive_message_length", 8 * 1024 * 1024)])
server.stop(None)
```

```text
1000000 -> 1000000 bytes
5000000 -> RESOURCE_EXHAUSTED - Received message larger than max (5000005 vs. 4194304))
5000000 -> 5000000 bytes
```

## When you need this

- **Needed:** high load and large data.
- **Not needed:** optimizing without measurements.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the size limit |
| [2. Advanced](advanced.en.md) | compression and channels |
| [3. Expert](expert.en.md) | where time goes, how to measure |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: testing and tooling](../13-testing-and-tooling/overview.en.md)
- [Load balancing](../10-load-balancing-and-proxies/overview.en.md)
- [Observability: metrics](../../../observability/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)

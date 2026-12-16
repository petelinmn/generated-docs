---
title: "Performance: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Performance: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## When compression helps

`gzip_sizes.py`:

```python
import gzip
import os

import blob_pb2

for label, data in (("repetitive", b"status=ok;" * 1000), ("random", os.urandom(10_000)), ("tiny", b"ok")):
    raw = blob_pb2.Blob(data=data).SerializeToString()
    print(f"{label:10} {len(raw):6} -> {len(gzip.compress(raw)):6}")
```

```text
repetitive  10003 ->     73
random      10003 ->  10026
tiny            4 ->     24
```

Repetitive data shrinks a hundredfold, random and tiny data grows, and CPU time is always spent.

## Channels

- One channel per address for the whole application.
- Many long streams can hit the limit of concurrent HTTP/2 streams of a connection (often 100): new calls wait. In .NET `SocketsHttpHandler.EnableMultipleHttp2Connections = true` helps.

## Also

- `ReadOnlyMemory<byte>` and `UnsafeByteOperations` reduce copying of large `bytes`;
- asynchronous handlers without blocking;
- the garbage collector: Server GC for a server.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Performance best practices with gRPC (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC: Performance best practices](https://grpc.io/docs/guides/performance/)
- [gRPC: Compression](https://grpc.io/docs/guides/compression/)
- [Reliable gRPC services with deadlines and message limits (.NET configuration)](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)

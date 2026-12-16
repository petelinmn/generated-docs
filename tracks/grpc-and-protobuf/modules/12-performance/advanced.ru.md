---
title: "Производительность: продвинутая теория"
lang: ru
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

# Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Когда сжатие помогает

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

Повторяющиеся данные сжимаются в сотни раз, случайные и крошечные — растут, а процессорное время тратится всегда.

## Каналы

- Один канал на адрес на всё приложение.
- Много долгих потоков могут упереться в лимит одновременных HTTP/2-потоков соединения (часто 100): новые вызовы ждут. В .NET помогает `SocketsHttpHandler.EnableMultipleHttp2Connections = true`.

## Что ещё

- `ReadOnlyMemory<byte>` и `UnsafeByteOperations` уменьшают копирования крупных `bytes`;
- асинхронные обработчики без блокировок;
- сборщик мусора: Server GC для сервера.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Performance best practices with gRPC (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC: Performance best practices](https://grpc.io/docs/guides/performance/)
- [gRPC: Compression](https://grpc.io/docs/guides/compression/)
- [Reliable gRPC services with deadlines and message limits (.NET configuration)](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)

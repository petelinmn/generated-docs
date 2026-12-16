---
title: "The wire format: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# The wire format: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## HTTP/2 frames

A small TCP proxy stands between the client and the server, forwards bytes and reads frame headers.

`frames.py`:

```python
import socket
import threading
from concurrent import futures

import grpc

import wire_pb2
import wire_pb2_grpc

TYPES = {0: "DATA", 1: "HEADERS"}          # other frame types are skipped


class Echo(wire_pb2_grpc.EchoServicer):
    def Say(self, request, context):
        return wire_pb2.Text(value=request.value.upper())


def pump(source, target, label, skip_preface):
    buffer = b""
    try:
        while chunk := source.recv(65536):
            target.sendall(chunk)                        # forward unchanged, then inspect
            buffer += chunk
            if skip_preface and len(buffer) >= 24:
                buffer, skip_preface = buffer[24:], False  # "PRI * HTTP/2.0..."
            while not skip_preface and len(buffer) >= 9:
                length = int.from_bytes(buffer[:3], "big")
                if len(buffer) < 9 + length:
                    break
                kind, stream = buffer[3], int.from_bytes(buffer[5:9], "big")
                if kind in TYPES and stream:
                    detail = f" {buffer[9:9 + length].hex(' ')}" if kind == 0 else ""
                    log.append(f"{label} {TYPES[kind]:7} stream={stream}{detail}")
                buffer = buffer[9 + length:]
    except OSError:
        pass                                         # the call is over, the sockets closed


log = []
server = grpc.server(futures.ThreadPoolExecutor(max_workers=2))
wire_pb2_grpc.add_EchoServicer_to_server(Echo(), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()

listener = socket.create_server(("127.0.0.1", 0))        # a tiny TCP proxy between them


def proxy():
    client, _ = listener.accept()
    upstream = socket.create_connection(("127.0.0.1", port))
    threading.Thread(target=pump, args=(client, upstream, "->", True), daemon=True).start()
    pump(upstream, client, "<-", False)


threading.Thread(target=proxy, daemon=True).start()
with grpc.insecure_channel(f"127.0.0.1:{listener.getsockname()[1]}") as channel:
    print(wire_pb2_grpc.EchoStub(channel).Say(wire_pb2.Text(value="hi"), timeout=5).value)
    print("\n".join(log))
server.stop(None)
```

```text
HI
-> HEADERS stream=1
-> DATA    stream=1 00 00 00 00 04 0a 02 68 69
<- HEADERS stream=1
<- DATA    stream=1 00 00 00 00 04 0a 02 48 49
<- HEADERS stream=1
```

The whole structure of a call is visible:

1. `HEADERS` from the client: method, path, metadata, `grpc-timeout`.
2. `DATA`: the prefix `00` (not compressed) `00 00 00 04` (length) and the message `0a 02 68 69`.
3. The server's `HEADERS`, `DATA` with the reply and a final `HEADERS`, which are the trailers with `grpc-status`.

All frames of a call carry one stream number.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113.html)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541.html)

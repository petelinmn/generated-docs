---
title: "The wire format: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# The wire format: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Protocol Buffers](../02-protobuf-basics/overview.en.md), [RPC and gRPC](../01-rpc-and-grpc-intro/overview.en.md) · **Time:** ~3 h

The module takes the bytes of a call apart by hand. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## Varint and tags

`wire.proto`:

```protobuf
syntax = "proto3";
package wire.v1;

message Sample {
  int32 a = 1;
  string b = 2;
  sint32 c = 3;
  int32 d = 4;
  repeated int32 e = 5;
}

message Text { string value = 1; }

service Echo {
  rpc Say(Text) returns (Text);
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. wire.proto
```

`manual.py` encodes a message by its own hands and compares with the library:

```python
import wire_pb2


def varint(n):
    out = bytearray()
    while True:
        byte, n = n & 0x7F, n >> 7
        out.append(byte | (0x80 if n else 0))     # high bit: "more bytes follow"
        if not n:
            return bytes(out)


def zigzag(n):
    return (n << 1) ^ (n >> 31)                   # small negatives become small positives


print("150      ->", varint(150).hex(" "))
tag = lambda field, wire_type: varint(field << 3 | wire_type)
mine = tag(1, 0) + varint(150) + tag(2, 2) + varint(2) + b"hi" + tag(3, 0) + varint(zigzag(-1))
real = wire_pb2.Sample(a=150, b="hi", c=-1).SerializeToString()
print("by hand :", mine.hex(" "))
print("protobuf:", real.hex(" "))
print("int32 -1:", len(wire_pb2.Sample(d=-1).SerializeToString()), "bytes")
print("sint32 -1:", len(wire_pb2.Sample(c=-1).SerializeToString()), "bytes")
print("packed  :", wire_pb2.Sample(e=[1, 2, 300]).SerializeToString().hex(" "))
```

```text
150      -> 96 01
by hand : 08 96 01 12 02 68 69 18 01
protobuf: 08 96 01 12 02 68 69 18 01
int32 -1: 11 bytes
sint32 -1: 2 bytes
packed  : 2a 04 01 02 ac 02
```

- A varint keeps 7 bits per byte; the high bit means "more follows".
- A tag equals `(number << 3) | type`.
- A negative `int32` takes 10 bytes of value, `sint32` one thanks to ZigZag.

## What to remember

- No names in the bytes
- Variable-length numbers
- Negatives as `sint`
- A 5-byte prefix per message
- The status is in trailers

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113.html)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541.html)

---
title: "RPC and gRPC: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# RPC and gRPC: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Message size

The same data in protobuf and JSON:

`order.proto`:

```protobuf
syntax = "proto3";

message Order {
  int64 id = 1;
  string customer = 2;
  double total = 3;
  bool paid = 4;
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. order.proto
```

```python
import json
import order_pb2

order = order_pb2.Order(id=1234567, customer="Ann", total=99.5, paid=True)
binary = order.SerializeToString()
text = json.dumps({"id": 1234567, "customer": "Ann", "total": 99.5, "paid": True}, separators=(",", ":"))

print("protobuf", len(binary), binary.hex(" "))
print("json    ", len(text), text)
```

```text
protobuf 20 08 87 ad 4b 12 03 41 6e 6e 19 00 00 00 00 00 e0 58 40 20 01
json     56 {"id":1234567,"customer":"Ann","total":99.5,"paid":true}
```

Protobuf has no field names, only their numbers and values. Hence the compactness and its other side: without the schema the bytes cannot be read meaningfully.

## gRPC or REST

| Criterion | gRPC | REST + JSON |
|---|---|---|
| contract | required, `.proto` | optional (OpenAPI) |
| format | binary | text |
| transport | HTTP/2 | any HTTP |
| streams | both directions | not built in (SSE, WebSocket separately) |
| browser | only through gRPC-Web or a proxy | directly |
| debugging | tools needed (`grpcurl`) | `curl`, DevTools |

GraphQL solves another task: the client chooses the fields of the reply itself.

## Where it fits

Calls between your own services, streaming data, different languages on client and server, strict demands on latency and traffic. For a public API with unknown clients REST is usually simpler.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison)

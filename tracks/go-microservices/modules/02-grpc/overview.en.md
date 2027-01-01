---
title: "02 · gRPC"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 02-grpc
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · gRPC

🌐 [Русский](overview.ru.md) · **English**

> In gRPC services agree by a `.proto` file, and a generator writes the code of the client and the server from it.

## In brief

The module teaches the warehouse to answer the order service over gRPC: a contract, a server, a client, error codes and deadlines.

## Key ideas

- The contract is primary, the Go code is its consequence.
- A call looks like a function but is a network: every call has a deadline.
- An error is a code (`NotFound`, `FailedPrecondition`) and a text; decisions are made by the code.
- One connection serves many calls at once.

## Minimal example

The contract of the warehouse:

`proto/shop/stock/v1/stock.proto`:

```protobuf
syntax = "proto3";
package shop.stock.v1;
option go_package = "shop/gen/stock/v1;stockv1";

service StockService {
  rpc Reserve(ReserveRequest) returns (ReserveResponse);
  rpc Watch(WatchRequest) returns (stream WatchResponse);
}

message ReserveRequest {
  string order_id = 1;
  string sku = 2;
  int32 count = 3;
}
message ReserveResponse { int32 left = 1; }

message WatchRequest { string sku = 1; }
message WatchResponse { int32 left = 1; }
```

The server and the client are in the [basic theory](basics.en.md).

## When to use it and when not

| Situation | What to choose |
|---|---|
| service ↔ service | gRPC |
| a browser, foreign clients | [HTTP and JSON](../../../rest/overview.en.md) |
| the answer is not needed now | [messages](../04-messaging/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a contract, generation, a server and a client, codes and deadlines |
| [2. Advanced](advanced.en.md) | streams, interceptors, error details |
| [3. Expert](expert.en.md) | balancing, connections, limits, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 02-grpc level 5` |
| 6. Tests | not created yet — `/learn go-microservices 02-grpc level 6` |

## Related materials

- [Service skeleton](../01-service-skeleton/overview.en.md)
- [Contracts and evolution](../03-contracts/overview.en.md)
- [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)
- [Microservice communication](../../../microservices/modules/03-communication/overview.en.md)

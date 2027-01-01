---
title: "03 · Contracts and evolution"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 03-contracts
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Contracts and evolution

🌐 [Русский](overview.ru.md) · **English**

> Neighbours cannot be updated at the same moment. So a contract is changed in a way that lets the old and the new version understand each other.

## In brief

The module is about which contract changes are safe, how to entrust the check to a tool and what to do when a safe way is impossible.

## Key ideas

- A field may be added; removing or renaming breaks neighbours.
- In protobuf the number of a field matters, in JSON its name.
- The compatibility check is a CI step: `buf breaking`, `oasdiff`.
- A big change is two versions side by side and not one replacement.

## Minimal example

The first version of an event:

`proto/shop/orders/v1/orders.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  int64 number = 1;
  string sku = 2;
  int32 count = 3;
}
```

```bash
buf build -o v1.binpb && echo "saved the released contract"
```

```text
saved the released contract
```

A city was added:

`next.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  int64 number = 1;
  string sku = 2;
  int32 count = 3;
  string city = 4; // new
}
```

```bash
cp next.proto proto/shop/orders/v1/orders.proto
buf breaking --against v1.binpb && echo "compatible"
```

```text
compatible
```

## When to use it and when not

| Situation | What to do |
|---|---|
| services are released separately | the check in CI is obligatory |
| events are stored for months | old versions are read for ever |
| one program, one team | the compiler and tests |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | which changes are safe, the `buf breaking` check |
| [2. Advanced](advanced.en.md) | JSON and zero values, event versions, OpenAPI |
| [3. Expert](expert.en.md) | unknown fields, enums, the order of releases, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 03-contracts level 5` |
| 6. Tests | not created yet — `/learn go-microservices 03-contracts level 6` |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Message brokers](../04-messaging/overview.en.md)
- [Versioning and evolution of microservices](../../../microservices/modules/15-versioning-and-evolution/overview.en.md)
- [Protobuf schema evolution](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.en.md)
